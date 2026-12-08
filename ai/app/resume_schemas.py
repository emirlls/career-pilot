from typing import Literal

from pydantic import BaseModel, ConfigDict, Field, model_validator


def to_camel_case(value: str) -> str:
    first, *rest = value.split("_")
    return first + "".join(part.capitalize() for part in rest)


class ResumeModel(BaseModel):
    model_config = ConfigDict(extra="forbid", alias_generator=to_camel_case, populate_by_name=True)


class ResumeExperience(ResumeModel):
    company: str | None = Field(default=None, max_length=200)
    title: str | None = Field(default=None, max_length=200)
    start_date: str | None = Field(default=None, pattern=r"^\d{4}(-(0[1-9]|1[0-2]))?$")
    end_date: str | None = Field(default=None, pattern=r"^\d{4}(-(0[1-9]|1[0-2]))?$")
    is_current: bool = False
    description: str | None = Field(default=None, max_length=4_000)
    skills: list[str] = Field(default_factory=list, max_length=50)
    evidence: str | None = Field(default=None, max_length=1_000)

    @model_validator(mode="after")
    def validate_date_range(self) -> "ResumeExperience":
        if self.is_current and self.end_date is not None:
            raise ValueError("current experience cannot have an end date")
        if _date_range_is_invalid(self.start_date, self.end_date):
            raise ValueError("experience end date cannot be before the start date")
        return self


class ResumeEducation(ResumeModel):
    institution: str | None = Field(default=None, max_length=200)
    degree: str | None = Field(default=None, max_length=200)
    field: str | None = Field(default=None, max_length=200)
    start_date: str | None = Field(default=None, pattern=r"^\d{4}(-(0[1-9]|1[0-2]))?$")
    end_date: str | None = Field(default=None, pattern=r"^\d{4}(-(0[1-9]|1[0-2]))?$")
    evidence: str | None = Field(default=None, max_length=1_000)

    @model_validator(mode="after")
    def validate_date_range(self) -> "ResumeEducation":
        if _date_range_is_invalid(self.start_date, self.end_date):
            raise ValueError("education end date cannot be before the start date")
        return self


class ResumeSkill(ResumeModel):
    name: str = Field(min_length=1, max_length=100)
    category: Literal["technical", "language", "tool", "other"]
    evidence: str | None = Field(default=None, max_length=1_000)
    confidence: float = Field(ge=0, le=1)


class ResumeLanguage(ResumeModel):
    name: str = Field(min_length=1, max_length=100)
    level: str | None = Field(default=None, max_length=100)
    evidence: str | None = Field(default=None, max_length=1_000)


class ParsedResume(ResumeModel):
    full_name: str | None = Field(default=None, max_length=200)
    headline: str | None = Field(default=None, max_length=300)
    summary: str | None = Field(default=None, max_length=4_000)
    location: str | None = Field(default=None, max_length=200)
    experiences: list[ResumeExperience] = Field(default_factory=list, max_length=100)
    education: list[ResumeEducation] = Field(default_factory=list, max_length=100)
    skills: list[ResumeSkill] = Field(default_factory=list, max_length=100)
    languages: list[ResumeLanguage] = Field(default_factory=list, max_length=50)
    certifications: list[str] = Field(default_factory=list, max_length=100)


class ParsedResumeResponse(ResumeModel):
    model: str
    prompt_version: str
    extracted_text: str
    parsed_resume: ParsedResume


def _date_range_is_invalid(start_date: str | None, end_date: str | None) -> bool:
    if start_date is None or end_date is None:
        return False
    normalized_start = start_date if len(start_date) == 7 else f"{start_date}-01"
    normalized_end = end_date if len(end_date) == 7 else f"{end_date}-12"
    return normalized_end < normalized_start
