import json
import os

import httpx
import pytest

from app.answer_schema import answer_schema
from app.ollama_client import LocalModelAnswerCutOff, LocalModelBadResponse
from app.resume_answers import ResumeHistoryAnswer, ResumeOverviewAnswer
from app.resume_schemas import (
    DESCRIPTION_MAX_LENGTH,
    EVIDENCE_MAX_LENGTH,
    EXPERIENCE_SKILLS_MAX_COUNT,
    SKILLS_MAX_COUNT,
    SUMMARY_MAX_LENGTH,
)
from app.resume_service import ResumeService
from tests.conftest import FakeOllama, ollama_answer

RESUME_TEXT = (
    "Ayşe Yılmaz\n"
    "Backend Developer - Acme (2020-01 - devam)\n"
    "Ödeme servislerini C# ve PostgreSQL ile geliştirdim; dağıtımları Docker ile yaptım.\n"
    "Yetenekler: C#, PostgreSQL, Docker\n"
    "İngilizce B2\n"
    "Orta Doğu Teknik Üniversitesi, Bilgisayar Mühendisliği (2014 - 2019)"
)


def overview_output(**overrides) -> str:
    overview = {
        "fullName": "Ayşe Yılmaz",
        "headline": "Backend Developer",
        "summary": None,
        "location": None,
        "skills": [
            {"name": "C#", "category": "language"},
            {"name": "postgresql", "category": "technical"},
            {"name": "PostgreSQL", "category": "technical"},
            {"name": "Kubernetes", "category": "tool"},
        ],
        "languages": [{"name": "İngilizce", "level": "B2"}],
        "certifications": ["AWS Certified Developer"],
    }
    overview.update(overrides)
    return json.dumps(overview)


def history_output(**overrides) -> str:
    history = {
        "experiences": [
            {
                "company": "Acme",
                "title": "Backend Developer",
                "startDate": "2020-01",
                "endDate": None,
                "isCurrent": True,
                "description": "Ödeme servislerini geliştirdim.",
                "skills": ["C#", "Kubernetes"],
            }
        ],
        "education": [
            {
                "institution": "Orta Doğu Teknik Üniversitesi",
                "degree": None,
                "field": "Bilgisayar Mühendisliği",
                "startDate": "2014",
                "endDate": "2019",
            }
        ],
    }
    history.update(overrides)
    return json.dumps(history)


def service_with(make_client, *answers: str, max_prompt_characters: int = 12_000) -> tuple[ResumeService, FakeOllama]:
    fake = FakeOllama(*(ollama_answer(answer) for answer in answers))
    return ResumeService(make_client(fake), max_prompt_characters), fake


async def test_the_overview_is_read_in_one_answer_and_grounded_in_the_text(make_client) -> None:
    service, fake = service_with(make_client, overview_output())

    resume = await service.parse_overview(RESUME_TEXT)

    assert [skill.name for skill in resume.skills] == ["C#", "postgresql"]
    assert resume.languages[0].name == "İngilizce"
    assert resume.certifications == []
    assert resume.experiences == [] and resume.education == []
    assert len(fake.requests) == 1
    assert fake.requests[0]["format"] == answer_schema(ResumeOverviewAnswer)
    assert fake.requests[0]["options"]["temperature"] == 0


async def test_evidence_is_quoted_from_the_resume_by_code_not_written_by_the_model(make_client) -> None:
    service, fake = service_with(make_client, overview_output(), history_output())

    resume = await service.parse(RESUME_TEXT)

    for skill in resume.skills:
        assert skill.evidence is not None and skill.evidence in RESUME_TEXT
        assert skill.name.casefold() in skill.evidence.casefold()
        assert len(skill.evidence) <= EVIDENCE_MAX_LENGTH
        assert 0 < skill.confidence <= 1
    assert resume.languages[0].evidence == "İngilizce B2"
    assert resume.experiences[0].evidence == "Backend Developer - Acme (2020-01 - devam)"
    assert resume.education[0].evidence == "Orta Doğu Teknik Üniversitesi, Bilgisayar Mühendisliği (2014 - 2019)"
    schemas = json.dumps([request["format"] for request in fake.requests])
    assert "evidence" not in schemas and "confidence" not in schemas


async def test_the_history_is_read_in_its_own_answer(make_client) -> None:
    service, fake = service_with(make_client, history_output())

    resume = await service.parse_history(RESUME_TEXT)

    assert resume.experiences[0].company == "Acme"
    assert resume.experiences[0].skills == ["C#"]
    assert resume.education[0].field == "Bilgisayar Mühendisliği"
    assert resume.skills == []
    assert fake.requests[0]["format"] == answer_schema(ResumeHistoryAnswer)


async def test_a_full_parse_reads_the_overview_then_the_history(make_client) -> None:
    service, fake = service_with(make_client, overview_output(), history_output())

    resume = await service.parse(RESUME_TEXT)

    assert resume.full_name == "Ayşe Yılmaz"
    assert [skill.name for skill in resume.skills] == ["C#", "postgresql"]
    assert resume.experiences[0].title == "Backend Developer"
    assert [request["format"] for request in fake.requests] == [
        answer_schema(ResumeOverviewAnswer),
        answer_schema(ResumeHistoryAnswer),
    ]


async def test_both_stages_send_the_resume_before_their_own_rules(make_client) -> None:
    # The runtime reuses its reading of a shared beginning, so the second stage does not read the resume again.
    service, fake = service_with(make_client, overview_output(), history_output())

    await service.parse(RESUME_TEXT)

    overview, history = (request["messages"] for request in fake.requests)
    assert overview[0] == history[0]
    shared = os.path.commonprefix([overview[1]["content"], history[1]["content"]])
    resume = json.dumps(RESUME_TEXT, ensure_ascii=False)
    assert resume in shared
    resume_end = overview[1]["content"].index(resume) + len(resume)
    assert "skills" in overview[1]["content"][resume_end:]
    assert "experiences" in history[1]["content"][resume_end:]


async def test_dates_the_model_writes_differently_are_corrected_instead_of_rejected(make_client) -> None:
    experiences = [
        {"company": "Acme", "title": "Backend Developer", "startDate": "2024-07-01", "endDate": "2026-11-30",
         "isCurrent": True, "description": None, "skills": []},
        {"company": "Acme", "title": "Stajyer", "startDate": "2024-05-01", "endDate": "2024-02-29",
         "isCurrent": False, "description": None, "skills": []},
        {"company": "Acme", "title": "Gönüllü", "startDate": "Ocak 2023", "endDate": "2023-1",
         "isCurrent": False, "description": None, "skills": []},
    ]
    education = [{"institution": "Orta Doğu Teknik Üniversitesi", "degree": None, "field": None,
                  "startDate": "2019-09-01", "endDate": "2024-07-31"}]
    service, fake = service_with(make_client, history_output(experiences=experiences, education=education))

    resume = await service.parse_history(RESUME_TEXT)

    current, ended_before_start, unreadable = resume.experiences
    assert (current.start_date, current.end_date, current.is_current) == ("2024-07", None, True)
    assert (ended_before_start.start_date, ended_before_start.end_date) == ("2024-05", None)
    assert (unreadable.start_date, unreadable.end_date) == (None, "2023-01")
    assert (resume.education[0].start_date, resume.education[0].end_date) == ("2019-09", "2024-07")
    assert len(fake.requests) == 1


async def test_fields_the_model_adds_on_its_own_are_ignored(make_client) -> None:
    skills = [{"name": "C#", "category": "language", "evidence": "C#", "confidence": 0.9}]
    service, fake = service_with(make_client, overview_output(skills=skills, extra="x"))

    resume = await service.parse_overview(RESUME_TEXT)

    assert [skill.name for skill in resume.skills] == ["C#"]
    assert len(fake.requests) == 1


async def test_an_unknown_skill_category_is_kept_as_other(make_client) -> None:
    service, _ = service_with(make_client, overview_output(skills=[{"name": "Docker", "category": "devops"}]))

    resume = await service.parse_overview(RESUME_TEXT)

    assert resume.skills[0].category == "other"


async def test_an_invalid_answer_is_repaired_once(make_client) -> None:
    service, fake = service_with(make_client, '{"fullName": "Ayşe', overview_output())

    resume = await service.parse_overview(RESUME_TEXT)

    assert resume.full_name == "Ayşe Yılmaz"
    assert len(fake.requests) == 2
    assert fake.requests[1]["messages"][-1]["role"] == "user"


async def test_a_second_invalid_answer_is_a_bad_response(make_client) -> None:
    service, _ = service_with(make_client, "not json", "still not json")

    with pytest.raises(LocalModelBadResponse):
        await service.parse_history(RESUME_TEXT)


async def test_only_the_prompt_limit_of_the_text_is_sent(make_client) -> None:
    service, fake = service_with(make_client, overview_output(), max_prompt_characters=2_000)

    await service.parse_overview(RESUME_TEXT + "\n" + "x" * 5_000)

    content = fake.requests[0]["messages"][1]["content"]
    assert "x" * 1_500 in content and "x" * 2_000 not in content


async def test_an_answer_cut_off_at_the_output_limit_is_not_repaired(make_client) -> None:
    cut_off = httpx.Response(
        200,
        json={"model": "qwen3:4b", "message": {"role": "assistant", "content": '{"fullName": "Ay'}, "done_reason": "length"},
    )
    fake = FakeOllama(cut_off)
    service = ResumeService(make_client(fake), max_prompt_characters=12_000)

    with pytest.raises(LocalModelAnswerCutOff):
        await service.parse_overview(RESUME_TEXT)

    assert len(fake.requests) == 1


async def test_overlong_text_and_lists_are_shortened_instead_of_rejected(make_client) -> None:
    experience = json.loads(history_output())["experiences"][0] | {
        "description": "Ödeme servisleri geliştirdim. " * 100,
        "skills": ["C#"] * 30,
    }
    skills = [{"name": "C#", "category": "technical"}] * 60
    service, _ = service_with(
        make_client, overview_output(summary="Özet. " * 400, skills=skills), history_output(experiences=[experience])
    )

    resume = await service.parse(RESUME_TEXT)

    assert len(resume.summary) <= SUMMARY_MAX_LENGTH
    assert len(resume.experiences[0].description) <= DESCRIPTION_MAX_LENGTH
    assert resume.experiences[0].description.endswith("geliştirdim.")
    assert len(resume.experiences[0].skills) <= EXPERIENCE_SKILLS_MAX_COUNT


async def test_a_spoken_language_listed_as_a_skill_is_kept_only_in_languages(make_client) -> None:
    text = RESUME_TEXT + "\nAlmanca A2\nPython"
    skills = [
        {"name": "Python", "category": "language"},
        {"name": "İngilizce (B2)", "category": "language"},
        {"name": "almanca", "category": "other"},
    ]
    languages = [{"name": "İngilizce", "level": "B2"}, {"name": "Almanca", "level": "A2"}]
    service, _ = service_with(make_client, overview_output(skills=skills, languages=languages))

    resume = await service.parse_overview(text)

    assert [skill.name for skill in resume.skills] == ["Python"]
    assert [language.name for language in resume.languages] == ["İngilizce", "Almanca"]


def test_the_answer_schemas_tell_the_model_the_limits() -> None:
    overview = answer_schema(ResumeOverviewAnswer)
    history = answer_schema(ResumeHistoryAnswer)

    assert overview["properties"]["skills"]["maxItems"] == SKILLS_MAX_COUNT
    assert history["$defs"]["ExperienceAnswer"]["properties"]["skills"]["maxItems"] == EXPERIENCE_SKILLS_MAX_COUNT
