import re
import unicodedata
from collections.abc import Callable
from typing import Annotated, Any, Literal

from pydantic import BaseModel, BeforeValidator, ConfigDict, Field, model_validator

# Output limits. A local model on CPU writes a few tokens a second and stops at its output limit, so a long resume
# copied out in full is cut off and fails. The schema tells the model these limits; text or lists that still run
# over are shortened (at a sentence or word end, so evidence stays a quote of the resume) instead of rejected.
SUMMARY_MAX_LENGTH = 400
DESCRIPTION_MAX_LENGTH = 400
EVIDENCE_MAX_LENGTH = 120
EXPERIENCE_EVIDENCE_MAX_LENGTH = 200
EXPERIENCE_SKILLS_MAX_COUNT = 10
SKILLS_MAX_COUNT = 40
NAME_MAX_LENGTH = 100
LANGUAGES_MAX_COUNT = 50
ENTRY_MAX_COUNT = 100
TITLE_MAX_LENGTH = 200
# The text a history request may carry: well above what a 10 MiB resume yields after extraction.
EXTRACTED_TEXT_MAX_LENGTH = 200_000


def shorten(limit: int) -> Callable[[Any], Any]:
    def shorten(value: Any) -> Any:
        if not isinstance(value, str) or len(value) <= limit:
            return value
        head = value[:limit]
        sentence_end = head.rfind(".")
        if sentence_end > 0:
            return head[: sentence_end + 1]
        word_end = head.rfind(" ")
        return (head[:word_end] if word_end > 0 else head).rstrip()

    return shorten


def first(count: int) -> Callable[[Any], Any]:
    return lambda value: value[:count] if isinstance(value, list) else value


def limited_text(limit: int) -> Any:
    return Annotated[str, BeforeValidator(shorten(limit)), Field(max_length=limit)]


def limited_list(item: type, count: int) -> Any:
    return Annotated[list[item], BeforeValidator(first(count)), Field(max_length=count)]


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
    description: limited_text(DESCRIPTION_MAX_LENGTH) | None = None
    skills: limited_list(str, EXPERIENCE_SKILLS_MAX_COUNT) = Field(default_factory=list)
    evidence: limited_text(EXPERIENCE_EVIDENCE_MAX_LENGTH) | None = None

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
    evidence: limited_text(EVIDENCE_MAX_LENGTH) | None = None

    @model_validator(mode="after")
    def validate_date_range(self) -> "ResumeEducation":
        if _date_range_is_invalid(self.start_date, self.end_date):
            raise ValueError("education end date cannot be before the start date")
        return self


class ResumeSkill(ResumeModel):
    name: str = Field(min_length=1, max_length=100)
    category: Literal["technical", "language", "tool", "other"]
    evidence: limited_text(EVIDENCE_MAX_LENGTH) | None = None
    confidence: float = Field(ge=0, le=1)


class ResumeLanguage(ResumeModel):
    name: str = Field(min_length=1, max_length=100)
    level: str | None = Field(default=None, max_length=100)
    evidence: limited_text(EVIDENCE_MAX_LENGTH) | None = None


class ParsedResume(ResumeModel):
    full_name: str | None = Field(default=None, max_length=200)
    headline: str | None = Field(default=None, max_length=300)
    summary: limited_text(SUMMARY_MAX_LENGTH) | None = None
    location: str | None = Field(default=None, max_length=200)
    experiences: list[ResumeExperience] = Field(default_factory=list, max_length=100)
    education: list[ResumeEducation] = Field(default_factory=list, max_length=100)
    skills: limited_list(ResumeSkill, SKILLS_MAX_COUNT) = Field(default_factory=list)
    languages: list[ResumeLanguage] = Field(default_factory=list, max_length=LANGUAGES_MAX_COUNT)
    certifications: list[str] = Field(default_factory=list, max_length=100)

    @model_validator(mode="after")
    def keep_spoken_languages_out_of_skills(self) -> "ParsedResume":
        # The model sometimes lists a spoken language ("İngilizce") as a skill as well; it belongs in languages only.
        spoken = {_language_key(language.name) for language in self.languages}
        self.skills = [skill for skill in self.skills if _language_key(skill.name) not in spoken]
        return self


class ParsedResumeResponse(ResumeModel):
    model: str
    prompt_version: str
    extracted_text: str
    parsed_resume: ParsedResume


class ResumeHistoryRequest(ResumeModel):
    """The text a resume overview returned: the history is read from it without sending the file again."""

    extracted_text: str = Field(min_length=1, max_length=EXTRACTED_TEXT_MAX_LENGTH, pattern=r"\S")


class ResumeHistoryResponse(ResumeModel):
    model: str
    prompt_version: str
    experiences: list[ResumeExperience]
    education: list[ResumeEducation]


def _language_key(name: str) -> str:
    """A language name without its level, case or accents: "İngilizce (C1)" and "ingilizce" are the same key."""
    without_level = re.sub(r"\(.*?\)", "", name)
    letters = unicodedata.normalize("NFKD", without_level.casefold())
    return "".join(char for char in letters if not unicodedata.combining(char)).strip()


def _date_range_is_invalid(start_date: str | None, end_date: str | None) -> bool:
    if start_date is None or end_date is None:
        return False
    normalized_start = start_date if len(start_date) == 7 else f"{start_date}-01"
    normalized_end = end_date if len(end_date) == 7 else f"{end_date}-12"
    return normalized_end < normalized_start
