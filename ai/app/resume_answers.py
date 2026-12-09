"""What the local model writes for a resume, in two short answers: an overview, then the work history.

The model writes only what it has to read from the text. Evidence quotes and confidence are added by code
(:mod:`app.resume_grounding`), which keeps the answers short: on CPU every written token costs about a third of a
second. These models are lenient on purpose. A small model writes a date with its day, sets an end date on a job it
also marks as ongoing or adds a field of its own; each of these is corrected here, because rejecting an answer means
writing it again, which takes as long as the first answer did.
"""

from __future__ import annotations

import re
from typing import Annotated, Any, Literal

from pydantic import BaseModel, BeforeValidator, ConfigDict, Field, model_validator

from app.resume_schemas import (
    DESCRIPTION_MAX_LENGTH,
    ENTRY_MAX_COUNT,
    EXPERIENCE_SKILLS_MAX_COUNT,
    LANGUAGES_MAX_COUNT,
    NAME_MAX_LENGTH,
    SKILLS_MAX_COUNT,
    SUMMARY_MAX_LENGTH,
    TITLE_MAX_LENGTH,
    first,
    limited_list,
    limited_text,
    to_camel_case,
)

SKILL_CATEGORIES = ("technical", "language", "tool", "other")

_DATE = re.compile(r"\s*(\d{4})(?:[-./](\d{1,2}))?(?:[-./]\d{1,2})?\s*")


def normalize_date(value: Any) -> str | None:
    """ "2024-07-01" and "2024-7" become "2024-07"; a year stays a year; anything else is unknown (None)."""
    if not isinstance(value, str):
        return None
    match = _DATE.fullmatch(value)
    if match is None:
        return None
    year, month = match.groups()
    if month is not None and 1 <= int(month) <= 12:
        return f"{year}-{int(month):02d}"
    return year


def _known_category(value: Any) -> Any:
    return value if value in SKILL_CATEGORIES else "other"


ResumeDate = Annotated[
    str | None, BeforeValidator(normalize_date), Field(default=None, description='"YYYY" or "YYYY-MM"')
]


class AnswerModel(BaseModel):
    model_config = ConfigDict(extra="ignore", alias_generator=to_camel_case, populate_by_name=True)


class SkillAnswer(AnswerModel):
    name: limited_text(NAME_MAX_LENGTH)
    category: Annotated[Literal["technical", "language", "tool", "other"], BeforeValidator(_known_category)]


class LanguageAnswer(AnswerModel):
    name: limited_text(NAME_MAX_LENGTH)
    level: limited_text(NAME_MAX_LENGTH) | None = None


class ResumeOverviewAnswer(AnswerModel):
    full_name: limited_text(TITLE_MAX_LENGTH) | None = None
    headline: limited_text(TITLE_MAX_LENGTH) | None = None
    summary: limited_text(SUMMARY_MAX_LENGTH) | None = None
    location: limited_text(TITLE_MAX_LENGTH) | None = None
    skills: limited_list(SkillAnswer, SKILLS_MAX_COUNT) = Field(default_factory=list)
    languages: limited_list(LanguageAnswer, LANGUAGES_MAX_COUNT) = Field(default_factory=list)
    certifications: Annotated[list[limited_text(TITLE_MAX_LENGTH)], BeforeValidator(first(ENTRY_MAX_COUNT))] = Field(
        default_factory=list
    )


def _later_or_unknown(start_date: str | None, end_date: str | None) -> str | None:
    """The end date, unless it falls before the start date: then which of the two is wrong is unknown."""
    if start_date is None or end_date is None:
        return end_date
    # "2024" compares as the whole year: it ends after "2024-05".
    normalized_start = start_date if len(start_date) == 7 else f"{start_date}-01"
    normalized_end = end_date if len(end_date) == 7 else f"{end_date}-12"
    return None if normalized_end < normalized_start else end_date


class ExperienceAnswer(AnswerModel):
    company: limited_text(TITLE_MAX_LENGTH) | None = None
    title: limited_text(TITLE_MAX_LENGTH) | None = None
    start_date: ResumeDate
    end_date: ResumeDate
    is_current: bool = False
    description: limited_text(DESCRIPTION_MAX_LENGTH) | None = None
    skills: limited_list(limited_text(NAME_MAX_LENGTH), EXPERIENCE_SKILLS_MAX_COUNT) = Field(default_factory=list)

    @model_validator(mode="after")
    def correct_dates(self) -> ExperienceAnswer:
        # An ongoing job has no end date; the model often fills in today's date.
        self.end_date = None if self.is_current else _later_or_unknown(self.start_date, self.end_date)
        return self


class EducationAnswer(AnswerModel):
    institution: limited_text(TITLE_MAX_LENGTH) | None = None
    degree: limited_text(TITLE_MAX_LENGTH) | None = None
    field: limited_text(TITLE_MAX_LENGTH) | None = None
    start_date: ResumeDate
    end_date: ResumeDate

    @model_validator(mode="after")
    def correct_dates(self) -> EducationAnswer:
        self.end_date = _later_or_unknown(self.start_date, self.end_date)
        return self


class ResumeHistoryAnswer(AnswerModel):
    experiences: limited_list(ExperienceAnswer, ENTRY_MAX_COUNT) = Field(default_factory=list)
    education: limited_list(EducationAnswer, ENTRY_MAX_COUNT) = Field(default_factory=list)
