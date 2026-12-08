import json
from io import BytesIO
from zipfile import ZIP_DEFLATED, ZipFile

import pytest
from fastapi.testclient import TestClient

from app.config import Settings
from app.embedding_service import EmbeddingService
from app.job_service import JobRequirementsService
from app.main import (
    app,
    client_dependency,
    embedding_service_dependency,
    job_service_dependency,
    resume_service_dependency,
    settings_dependency,
)
from app.resume_service import ResumeService
from tests.conftest import FakeOllama, ollama_answer, ollama_embeddings, unit_vector
from tests.test_resume_service import model_output


def docx(*paragraphs: str) -> bytes:
    body = "".join(f"<w:p><w:r><w:t>{text}</w:t></w:r></w:p>" for text in paragraphs)
    document = BytesIO()
    with ZipFile(document, "w", ZIP_DEFLATED) as archive:
        archive.writestr("[Content_Types].xml", "<Types/>")
        archive.writestr(
            "word/document.xml",
            f'<w:document xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main"><w:body>{body}</w:body></w:document>',
        )
    return document.getvalue()


@pytest.fixture
def api(settings: Settings, make_client):
    def factory(fake: FakeOllama) -> TestClient:
        client = make_client(fake)
        app.dependency_overrides[settings_dependency] = lambda: settings
        app.dependency_overrides[client_dependency] = lambda: client
        app.dependency_overrides[resume_service_dependency] = lambda: ResumeService(client, 12_000)
        app.dependency_overrides[job_service_dependency] = lambda: JobRequirementsService(client, 12_000)
        app.dependency_overrides[embedding_service_dependency] = lambda: EmbeddingService(client)
        return TestClient(app)

    yield factory
    app.dependency_overrides.clear()


def test_chat_answers_with_the_model_name(api) -> None:
    fake = FakeOllama(ollama_answer("Merhaba!"))

    response = api(fake).post("/v1/chat", json={"messages": [{"role": "user", "content": "Selam"}], "temperature": 0.2})

    assert response.status_code == 200
    assert response.json() == {"model": "qwen3:4b", "content": "Merhaba!"}
    assert fake.requests[0]["messages"][0]["role"] == "system"


def test_chat_rejects_system_messages_from_callers(api) -> None:
    response = api(FakeOllama()).post("/v1/chat", json={"messages": [{"role": "system", "content": "x"}]})

    assert response.status_code == 422


def test_a_resume_is_returned_in_the_camel_case_contract(api) -> None:
    fake = FakeOllama(ollama_answer(model_output()))
    files = {"file": ("cv.docx", docx("Ayşe Yılmaz", "Backend Developer - Acme", "C#, PostgreSQL"), "application/octet-stream")}

    response = api(fake).post("/v1/resumes/parse", files=files)

    assert response.status_code == 200
    body = response.json()
    assert set(body) == {"model", "promptVersion", "extractedText", "parsedResume"}
    assert body["promptVersion"] == "resume-parse-v2"
    assert body["extractedText"].startswith("Ayşe Yılmaz")
    assert body["parsedResume"]["experiences"][0]["isCurrent"] is True


@pytest.mark.parametrize(
    ("file_name", "content", "status_code"),
    [
        ("cv.txt", b"hello", 415),
        ("cv.pdf", b"", 422),
        ("cv.pdf", b"PK\x03\x04not a pdf", 422),
        ("cv.pdf", b"%PDF" + b"0" * (10 * 1024 * 1024), 413),
    ],
    ids=["unsupported-extension", "empty", "renamed-zip", "too-large"],
)
def test_unusable_files_are_rejected_without_calling_the_model(api, file_name, content, status_code) -> None:
    fake = FakeOllama()

    response = api(fake).post("/v1/resumes/parse", files={"file": (file_name, content, "application/octet-stream")})

    assert response.status_code == status_code
    assert fake.requests == []


def test_runtime_errors_keep_their_retryable_status(api) -> None:
    import httpx

    response = api(FakeOllama(httpx.Response(503))).post("/v1/chat", json={"messages": [{"role": "user", "content": "x"}]})

    assert response.status_code == 503
    assert json.loads(response.content)["detail"]


def test_job_requirements_are_returned_in_the_camel_case_contract(api) -> None:
    answer = json.dumps({"requiredSkills": ["C#"], "workMode": "remote", "minimumExperienceYears": 3})
    client = api(FakeOllama(ollama_answer(answer)))

    response = client.post(
        "/v1/jobs/requirements",
        json={"title": ".NET Developer", "description": "En az 3 yıl C# deneyimi. Tamamen uzaktan."},
    )

    assert response.status_code == 200
    body = response.json()
    assert body["promptVersion"] == "job-requirements-v1"
    assert body["requirements"]["requiredSkills"] == ["C#"]
    assert body["requirements"]["minimumExperienceYears"] == 3
    assert body["requirements"]["workMode"] == "remote"


def test_a_blank_job_description_is_rejected_without_calling_the_model(api) -> None:
    fake = FakeOllama()
    response = api(fake).post("/v1/jobs/requirements", json={"title": "Dev", "description": "   "})

    assert response.status_code == 422
    assert fake.requests == []



def test_embeddings_are_returned_in_the_camel_case_contract(api) -> None:
    fake = FakeOllama(ollama_embeddings(unit_vector(3, scale=2.0)))

    response = api(fake).post("/v1/embeddings", json={"inputType": "query", "inputs": ["Kubernetes"]})

    assert response.status_code == 200
    body = response.json()
    assert body["model"] == "qwen3-embedding:0.6b"
    assert body["inputVersion"] == "requirement-query-v1"
    assert body["dimensions"] == 1024
    assert body["embeddings"][0][3] == 1.0
    assert fake.requests[0]["input"][0].endswith("Query:Kubernetes")


def test_wrong_sized_embeddings_are_a_bad_gateway(api) -> None:
    fake = FakeOllama(ollama_embeddings([0.5, 0.5]))

    response = api(fake).post("/v1/embeddings", json={"inputType": "document", "inputs": ["Docker"]})

    assert response.status_code == 502


def test_readiness_reports_both_models(api) -> None:
    response = api(FakeOllama()).get("/health/ready")

    assert response.status_code == 200
    assert response.json()["missingModels"] == []
    assert response.json()["embeddingModel"] == "qwen3-embedding:0.6b"


def test_embedding_info_names_the_model_without_calling_it(api) -> None:
    fake = FakeOllama()

    response = api(fake).get("/v1/embeddings/info")

    assert response.status_code == 200
    assert response.json() == {"model": "qwen3-embedding:0.6b", "inputVersion": "requirement-query-v1", "dimensions": 1024}
    assert fake.requests == []
