from typing import Literal

from pydantic import Field, field_validator, model_validator

from app.resume_schemas import ResumeModel

MAX_TITLE_CHARACTERS = 200
MAX_DESCRIPTION_CHARACTERS = 30_000
MAX_SKILLS = 100
MAX_LANGUAGES = 30
MAX_EXPERIENCE_YEARS = 80


class JobRequirementsRequest(ResumeModel):
    title: str = Field(min_length=1, max_length=MAX_TITLE_CHARACTERS)
    description: str = Field(min_length=1, max_length=MAX_DESCRIPTION_CHARACTERS)

    @field_validator("title", "description")
    @classmethod
    def validate_not_blank(cls, value: str) -> str:
        if not value.strip():
            raise ValueError("value cannot be blank")
        return value


class JobRequirements(ResumeModel):
    required_skills: list[str] = Field(default_factory=list, max_length=MAX_SKILLS)
    preferred_skills: list[str] = Field(default_factory=list, max_length=MAX_SKILLS)
    language_requirements: list[str] = Field(default_factory=list, max_length=MAX_LANGUAGES)
    minimum_experience_years: int | None = Field(default=None, ge=0, le=MAX_EXPERIENCE_YEARS)
    maximum_experience_years: int | None = Field(default=None, ge=0, le=MAX_EXPERIENCE_YEARS)
    work_mode: Literal["onSite", "hybrid", "remote"] | None = None
    employment_type: Literal["fullTime", "partTime", "contract", "temporary", "internship"] | None = None
    location: str | None = Field(default=None, max_length=200)

    @field_validator("required_skills", "preferred_skills", "language_requirements")
    @classmethod
    def validate_items(cls, values: list[str]) -> list[str]:
        if any(not value.strip() or len(value) > 200 for value in values):
            raise ValueError("list items must be non-blank and at most 200 characters")
        return values

    @model_validator(mode="after")
    def validate_experience_range(self) -> "JobRequirements":
        minimum, maximum = self.minimum_experience_years, self.maximum_experience_years
        if minimum is not None and maximum is not None and maximum < minimum:
            raise ValueError("maximum experience cannot be below the minimum")
        return self


class JobRequirementsResponse(ResumeModel):
    model: str
    prompt_version: str
    requirements: JobRequirements
