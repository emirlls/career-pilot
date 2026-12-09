import json
from io import BytesIO
from zipfile import ZIP_DEFLATED, ZipFile

import pytest
from fastapi.testclient import TestClient

from app.config import Settings
from app.assistant_service import AssistantService
from app.embedding_service import EmbeddingService
from app.interview_service import InterviewService
from app.job_service import JobRequirementsService
from app.main import (
    app,
    assistant_service_dependency,
    client_dependency,
    embedding_service_dependency,
    interview_service_dependency,
    job_service_dependency,
    resume_service_dependency,
    settings_dependency,
)
from app.resume_service import ResumeService
from tests.conftest import FakeOllama, ollama_answer, ollama_embeddings, unit_vector
from tests.test_resume_service import history_output, overview_output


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
        app.dependency_overrides[assistant_service_dependency] = lambda: AssistantService(client, 12_000)
        app.dependency_overrides[interview_service_dependency] = lambda: InterviewService(client, 12_000)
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


def resume_file() -> dict:
    content = docx("Ayşe Yılmaz", "Backend Developer - Acme", "C#, PostgreSQL")
    return {"file": ("cv.docx", content, "application/octet-stream")}


def test_a_resume_is_returned_in_the_camel_case_contract(api) -> None:
    fake = FakeOllama(ollama_answer(overview_output()), ollama_answer(history_output()))

    response = api(fake).post("/v1/resumes/parse", files=resume_file())

    assert response.status_code == 200
    body = response.json()
    assert set(body) == {"model", "promptVersion", "extractedText", "parsedResume"}
    assert body["promptVersion"] == "resume-parse-v11"
    assert body["extractedText"].startswith("Ayşe Yılmaz")
    assert body["parsedResume"]["experiences"][0]["isCurrent"] is True
    assert body["parsedResume"]["skills"][0]["name"] == "C#"


def test_the_overview_of_a_resume_comes_with_its_text_and_without_its_history(api) -> None:
    fake = FakeOllama(ollama_answer(overview_output()))

    response = api(fake).post("/v1/resumes/parse/overview", files=resume_file())

    assert response.status_code == 200
    body = response.json()
    assert body["promptVersion"] == "resume-parse-v11"
    assert body["extractedText"].startswith("Ayşe Yılmaz")
    assert body["parsedResume"]["skills"][0]["name"] == "C#"
    assert body["parsedResume"]["experiences"] == []
    assert len(fake.requests) == 1


def test_the_history_of_a_resume_is_read_from_its_extracted_text(api) -> None:
    fake = FakeOllama(ollama_answer(history_output()))

    text = "Ayşe Yılmaz\nBackend Developer - Acme\nC#"

    response = api(fake).post("/v1/resumes/parse/history", json={"extractedText": text})

    assert response.status_code == 200
    body = response.json()
    assert set(body) == {"model", "promptVersion", "experiences", "education"}
    assert body["experiences"][0]["company"] == "Acme"
    assert body["experiences"][0]["evidence"] == "Backend Developer - Acme"


@pytest.mark.parametrize("text", ["", " ", "x" * 200_001], ids=["empty", "blank", "too-long"])
def test_history_needs_a_usable_text(api, text) -> None:
    fake = FakeOllama()

    response = api(fake).post("/v1/resumes/parse/history", json={"extractedText": text})

    assert response.status_code == 422
    assert fake.requests == []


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
    assert body["promptVersion"] == "job-requirements-v2"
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


def test_a_question_embedding_carries_the_question_instruction(api) -> None:
    fake = FakeOllama(ollama_embeddings(unit_vector(1)))

    response = api(fake).post("/v1/embeddings", json={"inputType": "question", "inputs": ["Hangi işlere başvurdum?"]})

    assert response.status_code == 200
    assert "career question" in fake.requests[0]["input"][0]
    assert fake.requests[0]["input"][0].endswith("Query:Hangi işlere başvurdum?")


def test_a_candidate_search_embedding_carries_the_search_instruction(api) -> None:
    fake = FakeOllama(ollama_embeddings(unit_vector(1)))

    response = api(fake).post("/v1/embeddings", json={"inputType": "search", "inputs": ["Kubernetes bilen backend"]})

    assert response.status_code == 200
    assert "recruiter's search" in fake.requests[0]["input"][0]
    assert fake.requests[0]["input"][0].endswith("Query:Kubernetes bilen backend")


def test_an_assistant_answer_is_returned_with_grounded_citations(api) -> None:
    answer = json.dumps({"answer": "C# deneyiminiz var [S1].", "citations": ["S1", "S9"]})
    fake = FakeOllama(ollama_answer(answer))

    response = api(fake).post(
        "/v1/assistant/answer",
        json={
            "question": "Hangi dilleri biliyorum?",
            "history": [{"role": "user", "content": "Merhaba"}, {"role": "assistant", "content": "Merhaba!"}],
            "sources": [{"id": "S1", "title": "CV — Acme", "text": "C# ile API geliştirdim."}],
        },
    )

    assert response.status_code == 200
    body = response.json()
    assert body["promptVersion"] == "career-assistant-v2"
    assert body["citations"] == ["S1"]
    assert body["grounded"] is True
    assert [message["role"] for message in fake.requests[0]["messages"]] == ["system", "user", "assistant", "user"]


def test_an_assistant_request_with_invalid_sources_is_rejected_without_calling_the_model(api) -> None:
    fake = FakeOllama()
    source = {"id": "S1", "title": "CV", "text": "x"}

    duplicate = api(fake).post("/v1/assistant/answer", json={"question": "Soru", "sources": [source, source]})
    bad_id = api(fake).post("/v1/assistant/answer", json={"question": "Soru", "sources": [{**source, "id": "X1"}]})

    assert duplicate.status_code == 422
    assert bad_id.status_code == 422
    assert fake.requests == []


def test_interview_questions_and_feedback_use_the_camel_case_contract(api) -> None:
    questions = json.dumps({"questions": [{"text": "Kendinizi tanıtın.", "category": "behavioral"}]})
    feedback = json.dumps({"summary": "Net bir yanıt.", "strengths": ["Somut örnek"], "improvements": ["Sonucu ölçün"]})
    client = api(FakeOllama(ollama_answer(questions), ollama_answer(feedback)))

    question_response = client.post(
        "/v1/interviews/questions", json={"targetRole": "Backend Developer", "questionCount": 3, "language": "tr"}
    )
    feedback_response = client.post(
        "/v1/interviews/feedback",
        json={"targetRole": "Backend Developer", "question": "Kendinizi tanıtın.", "answer": "Beş yıldır C# yazıyorum."},
    )

    assert question_response.status_code == 200
    assert question_response.json()["promptVersion"] == "interview-questions-v2"
    assert question_response.json()["questions"][0]["category"] == "behavioral"
    assert feedback_response.status_code == 200
    assert feedback_response.json()["feedback"]["improvements"] == ["Sonucu ölçün"]


def test_an_out_of_range_question_count_is_rejected(api) -> None:
    fake = FakeOllama()

    response = api(fake).post("/v1/interviews/questions", json={"targetRole": "Dev", "questionCount": 50})

    assert response.status_code == 422
    assert fake.requests == []
