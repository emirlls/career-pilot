import json

import httpx
import pytest

from app.answer_schema import answer_schema
from app.ollama_client import LocalModelAnswerCutOff, LocalModelBadResponse
from app.resume_schemas import (
    DESCRIPTION_MAX_LENGTH,
    EVIDENCE_MAX_LENGTH,
    EXPERIENCE_EVIDENCE_MAX_LENGTH,
    EXPERIENCE_SKILLS_MAX_COUNT,
    SKILLS_MAX_COUNT,
    SUMMARY_MAX_LENGTH,
    ParsedResume,
)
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


async def test_an_answer_cut_off_at_the_output_limit_is_not_repaired(make_client) -> None:
    cut_off = httpx.Response(
        200,
        json={"model": "qwen3:4b", "message": {"role": "assistant", "content": '{"fullName": "Ay'}, "done_reason": "length"},
    )
    fake = FakeOllama(cut_off)
    service = ResumeService(make_client(fake), max_prompt_characters=12_000)

    with pytest.raises(LocalModelAnswerCutOff):
        await service.parse(RESUME_TEXT)

    assert len(fake.requests) == 1


def test_overlong_text_and_lists_are_shortened_instead_of_rejected() -> None:
    experience = json.loads(model_output())["experiences"][0] | {
        "description": "Ödeme servisleri geliştirdim. " * 100,
        "evidence": "Backend Developer - Acme " * 40,
        "skills": [f"Skill {index}" for index in range(30)],
    }
    skills = [{"name": f"Skill {index}", "category": "technical", "evidence": "C# " * 200, "confidence": 0.9} for index in range(60)]

    resume = ParsedResume.model_validate_json(model_output(summary="Özet. " * 400, experiences=[experience], skills=skills))

    assert len(resume.summary) <= SUMMARY_MAX_LENGTH
    assert len(resume.experiences[0].description) <= DESCRIPTION_MAX_LENGTH
    assert resume.experiences[0].description.endswith("geliştirdim.")
    assert len(resume.experiences[0].evidence) <= EXPERIENCE_EVIDENCE_MAX_LENGTH
    assert len(resume.experiences[0].skills) == EXPERIENCE_SKILLS_MAX_COUNT
    assert len(resume.skills) == SKILLS_MAX_COUNT
    assert len(resume.skills[0].evidence) <= EVIDENCE_MAX_LENGTH


def test_a_spoken_language_listed_as_a_skill_is_kept_only_in_languages() -> None:
    skills = [
        {"name": "Python", "category": "language", "evidence": "Python", "confidence": 0.9},
        {"name": "İngilizce (C1)", "category": "language", "evidence": "İngilizce C1", "confidence": 0.9},
        {"name": "almanca", "category": "other", "evidence": "Almanca A2", "confidence": 0.6},
    ]
    languages = [
        {"name": "İngilizce", "level": "C1", "evidence": "İngilizce C1"},
        {"name": "Almanca", "level": "A2", "evidence": "Almanca A2"},
    ]

    resume = ParsedResume.model_validate_json(model_output(skills=skills, languages=languages))

    assert [skill.name for skill in resume.skills] == ["Python"]
    assert [language.name for language in resume.languages] == ["İngilizce", "Almanca"]


def test_the_answer_schema_tells_the_model_the_limits() -> None:
    schema = answer_schema(ParsedResume)

    assert schema["properties"]["skills"]["maxItems"] == SKILLS_MAX_COUNT
    assert schema["$defs"]["ResumeSkill"]["properties"]["evidence"]["anyOf"][0]["maxLength"] == EVIDENCE_MAX_LENGTH
