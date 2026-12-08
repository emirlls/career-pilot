from typing import Literal

from pydantic import Field, field_validator

from app.resume_schemas import ResumeModel

MIN_QUESTIONS = 3
MAX_QUESTIONS = 10
MAX_ROLE_CHARACTERS = 200
MAX_DESCRIPTION_CHARACTERS = 12_000
MAX_QUESTION_CHARACTERS = 500
MAX_ANSWER_CHARACTERS = 6_000
MAX_CONTEXT_CHARACTERS = 4_000
MAX_LIST_ITEMS = 5
MAX_ITEM_CHARACTERS = 400

Language = Literal["tr", "en"]
QuestionCategory = Literal["behavioral", "technical", "roleSpecific", "motivation"]


def _not_blank(value: str) -> str:
    if not value.strip():
        raise ValueError("value cannot be blank")
    return value


def _items(values: list[str]) -> list[str]:
    if any(not value.strip() or len(value) > MAX_ITEM_CHARACTERS for value in values):
        raise ValueError(f"list items must be non-blank and at most {MAX_ITEM_CHARACTERS} characters")
    return values


class InterviewQuestionsRequest(ResumeModel):
    target_role: str = Field(min_length=1, max_length=MAX_ROLE_CHARACTERS)
    job_description: str | None = Field(default=None, max_length=MAX_DESCRIPTION_CHARACTERS)
    requirements: list[str] = Field(default_factory=list, max_length=60)
    question_count: int = Field(default=5, ge=MIN_QUESTIONS, le=MAX_QUESTIONS)
    language: Language = "tr"

    @field_validator("target_role")
    @classmethod
    def validate_role(cls, value: str) -> str:
        return _not_blank(value)


class InterviewQuestion(ResumeModel):
    text: str = Field(min_length=1, max_length=MAX_QUESTION_CHARACTERS)
    category: QuestionCategory

    @field_validator("text")
    @classmethod
    def validate_text(cls, value: str) -> str:
        return _not_blank(value)


class InterviewQuestionSet(ResumeModel):
    questions: list[InterviewQuestion] = Field(min_length=1, max_length=MAX_QUESTIONS * 2)


class InterviewQuestionsResponse(ResumeModel):
    model: str
    prompt_version: str
    questions: list[InterviewQuestion]


class InterviewFeedbackRequest(ResumeModel):
    target_role: str = Field(min_length=1, max_length=MAX_ROLE_CHARACTERS)
    question: str = Field(min_length=1, max_length=MAX_QUESTION_CHARACTERS)
    answer: str = Field(min_length=1, max_length=MAX_ANSWER_CHARACTERS)
    job_context: str | None = Field(default=None, max_length=MAX_CONTEXT_CHARACTERS)
    language: Language = "tr"

    @field_validator("target_role", "question", "answer")
    @classmethod
    def validate_text(cls, value: str) -> str:
        return _not_blank(value)


class InterviewFeedback(ResumeModel):
    summary: str = Field(min_length=1, max_length=1_000)
    strengths: list[str] = Field(default_factory=list, max_length=MAX_LIST_ITEMS)
    improvements: list[str] = Field(default_factory=list, max_length=MAX_LIST_ITEMS)
    suggested_structure: str | None = Field(default=None, max_length=1_500)

    @field_validator("strengths", "improvements")
    @classmethod
    def validate_items(cls, values: list[str]) -> list[str]:
        return _items(values)


class InterviewFeedbackResponse(ResumeModel):
    model: str
    prompt_version: str
    feedback: InterviewFeedback
