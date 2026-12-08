from typing import Literal

from pydantic import Field, field_validator, model_validator

from app.resume_schemas import ResumeModel

MAX_QUESTION_CHARACTERS = 2_000
MAX_HISTORY_MESSAGES = 6
MAX_HISTORY_CHARACTERS = 4_000
MAX_SOURCES = 12
MAX_SOURCE_CHARACTERS = 1_500
MAX_ANSWER_CHARACTERS = 6_000
SOURCE_ID_PATTERN = r"^S([1-9]|1[0-2])$"


def _not_blank(value: str) -> str:
    if not value.strip():
        raise ValueError("value cannot be blank")
    return value


class AssistantMessage(ResumeModel):
    role: Literal["user", "assistant"]
    content: str = Field(min_length=1, max_length=MAX_HISTORY_CHARACTERS)

    @field_validator("content")
    @classmethod
    def validate_content(cls, value: str) -> str:
        return _not_blank(value)


class AssistantSource(ResumeModel):
    # Short ids the answer cites ("S1"); the API maps them back to the user's resume, jobs and notes.
    id: str = Field(pattern=SOURCE_ID_PATTERN)
    title: str = Field(min_length=1, max_length=200)
    text: str = Field(min_length=1, max_length=MAX_SOURCE_CHARACTERS)


class AssistantRequest(ResumeModel):
    question: str = Field(min_length=1, max_length=MAX_QUESTION_CHARACTERS)
    history: list[AssistantMessage] = Field(default_factory=list, max_length=MAX_HISTORY_MESSAGES)
    sources: list[AssistantSource] = Field(default_factory=list, max_length=MAX_SOURCES)

    @field_validator("question")
    @classmethod
    def validate_question(cls, value: str) -> str:
        return _not_blank(value)

    @model_validator(mode="after")
    def validate_unique_sources(self) -> "AssistantRequest":
        if len({source.id for source in self.sources}) != len(self.sources):
            raise ValueError("source ids must be unique")
        return self


class AssistantAnswer(ResumeModel):
    """What the model writes: the answer and the ids of the sources it used."""

    answer: str = Field(min_length=1, max_length=MAX_ANSWER_CHARACTERS)
    citations: list[str] = Field(default_factory=list, max_length=MAX_SOURCES)


class AssistantResponse(ResumeModel):
    model: str
    prompt_version: str
    answer: str
    citations: list[str]
    # False when the answer cites none of the given sources: the client must say it is not based on them.
    grounded: bool
