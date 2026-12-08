from pydantic import BaseModel

from app.answer_schema import answer_schema
from app.job_schemas import JobRequirements
from app.resume_schemas import ParsedResume


class Inner(BaseModel):
    name: str
    note: str | None = None


class Outer(BaseModel):
    title: str | None = None
    tags: list[str] = []
    inner: Inner | None = None


def test_every_property_of_the_root_and_nested_objects_is_required() -> None:
    schema = answer_schema(Outer)

    assert schema["required"] == ["title", "tags", "inner"]
    assert schema["$defs"]["Inner"]["required"] == ["name", "note"]


def test_the_model_itself_keeps_its_defaults() -> None:
    answer_schema(Outer)

    assert Outer.model_validate({}) == Outer()
    assert Outer.model_json_schema().get("required") is None


def test_fields_dropped_by_the_model_before_are_now_required() -> None:
    job = answer_schema(JobRequirements)["required"]
    resume = answer_schema(ParsedResume)

    assert {"preferredSkills", "minimumExperienceYears", "employmentType"} <= set(job)
    assert {"experiences", "education", "languages", "certifications"} <= set(resume["required"])
    assert "endDate" in resume["$defs"]["ResumeEducation"]["required"]
