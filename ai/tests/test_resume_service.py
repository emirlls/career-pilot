import json

import pytest

from app.answer_schema import answer_schema
from app.ollama_client import LocalModelBadResponse
from app.resume_schemas import ParsedResume
from app.resume_service import ResumeService
from tests.conftest import FakeOllama, ollama_answer

RESUME_TEXT = "Ayşe Yılmaz\nBackend Developer - Acme (2020-01 - devam)\nC#, PostgreSQL, Docker\nİngilizce B2"


def model_output(**overrides) -> str:
    resume = {
        "fullName": "Ayşe Yılmaz",
        "headline": "Backend Developer",
        "summary": None,
        "location": None,
        "experiences": [
            {
                "company": "Acme",
                "title": "Backend Developer",
                "startDate": "2020-01",
                "endDate": None,
                "isCurrent": True,
                "description": None,
                "skills": ["C#", "Kubernetes"],
                "evidence": "Backend Developer - Acme",
            }
        ],
        "education": [],
        "skills": [
            {"name": "C#", "category": "technical", "evidence": "C#, PostgreSQL", "confidence": 0.9},
            {"name": "postgresql", "category": "technical", "evidence": "invented phrase", "confidence": 0.8},
            {"name": "PostgreSQL", "category": "technical", "evidence": None, "confidence": 0.8},
            {"name": "Kubernetes", "category": "tool", "evidence": None, "confidence": 0.4},
        ],
        "languages": [{"name": "English", "level": "B2", "evidence": "İngilizce B2"}],
        "certifications": ["AWS Certified Developer"],
    }
    resume.update(overrides)
    return json.dumps(resume)


async def test_a_resume_is_parsed_and_grounded_in_its_text(make_client) -> None:
    fake = FakeOllama(ollama_answer(model_output()))
    service = ResumeService(make_client(fake), max_prompt_characters=12_000)

    resume = await service.parse(RESUME_TEXT)

    assert [skill.name for skill in resume.skills] == ["C#", "postgresql"]
    assert resume.skills[1].evidence is None
    assert resume.experiences[0].skills == ["C#"]
    assert resume.languages[0].name == "English"
    assert resume.certifications == []
    request = fake.requests[0]
    assert request["format"] == answer_schema(ParsedResume)
    assert request["options"]["temperature"] == 0


async def test_an_invalid_answer_is_repaired_once(make_client) -> None:
    fake = FakeOllama(ollama_answer('{"fullName": "Ayşe'), ollama_answer(model_output()))
    service = ResumeService(make_client(fake), max_prompt_characters=12_000)

    resume = await service.parse(RESUME_TEXT)

    assert resume.full_name == "Ayşe Yılmaz"
    assert len(fake.requests) == 2
    assert fake.requests[1]["messages"][-1]["role"] == "user"


async def test_a_second_invalid_answer_is_a_bad_response(make_client) -> None:
    broken = model_output(experiences=[{"startDate": "2024-01", "endDate": "2023-01"}])
    service = ResumeService(make_client(FakeOllama(ollama_answer(broken), ollama_answer(broken))), 12_000)

    with pytest.raises(LocalModelBadResponse):
        await service.parse(RESUME_TEXT)


async def test_only_the_prompt_limit_of_the_text_is_sent(make_client) -> None:
    fake = FakeOllama(ollama_answer(model_output()))
    service = ResumeService(make_client(fake), max_prompt_characters=2_000)

    await service.parse(RESUME_TEXT + "\n" + "x" * 5_000)

    assert len(fake.requests[0]["messages"][1]["content"]) < 2_100
