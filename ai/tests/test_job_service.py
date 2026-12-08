import json

import pytest

from app.answer_schema import answer_schema
from app.job_schemas import JobRequirements, JobRequirementsRequest
from app.job_service import JobRequirementsService, ground_requirements
from app.ollama_client import LocalModelBadResponse
from tests.conftest import FakeOllama, ollama_answer

POSTING = JobRequirementsRequest(
    title="Backend Developer",
    description="İstanbul ofisimiz için en az 3, en fazla 6 yıl deneyimli; C# ve PostgreSQL bilen. Docker bilgisi artı. İngilizce B2.",
)


def model_output(**overrides) -> str:
    requirements = {
        "requiredSkills": ["C#", "postgresql", "PostgreSQL", "Kubernetes"],
        "preferredSkills": ["Docker", "C#"],
        "languageRequirements": ["English B2"],
        "minimumExperienceYears": 3,
        "maximumExperienceYears": 7,
        "workMode": None,
        "employmentType": "fullTime",
        "location": "İstanbul",
    }
    requirements.update(overrides)
    return json.dumps(requirements)


async def test_requirements_are_grounded_in_the_posting(make_client) -> None:
    fake = FakeOllama(ollama_answer(model_output()))
    service = JobRequirementsService(make_client(fake), 12_000)

    requirements = await service.extract(POSTING)

    assert fake.requests[0]["format"] == answer_schema(JobRequirements)

    assert requirements.required_skills == ["C#", "postgresql"]
    assert requirements.preferred_skills == ["Docker"]
    assert requirements.language_requirements == ["English B2"]
    assert requirements.minimum_experience_years == 3
    assert requirements.maximum_experience_years is None
    assert requirements.location == "İstanbul"


async def test_an_invalid_answer_is_repaired_once(make_client) -> None:
    fake = FakeOllama(ollama_answer(model_output(workMode="office")), ollama_answer(model_output()))
    service = JobRequirementsService(make_client(fake), 12_000)

    requirements = await service.extract(POSTING)

    assert requirements.employment_type == "fullTime"
    assert len(fake.requests) == 2


async def test_a_second_invalid_answer_is_a_bad_response(make_client) -> None:
    fake = FakeOllama(ollama_answer("not json"), ollama_answer(model_output(minimumExperienceYears=9, maximumExperienceYears=2)))
    service = JobRequirementsService(make_client(fake), 12_000)

    with pytest.raises(LocalModelBadResponse):
        await service.extract(POSTING)


def test_unstated_values_are_cleared() -> None:
    requirements = JobRequirements(required_skills=["Rust"], location="Ankara", minimum_experience_years=10)

    grounded = ground_requirements(requirements, "C# developer, 2 yıl")

    assert grounded.required_skills == []
    assert grounded.location is None
    assert grounded.minimum_experience_years is None
