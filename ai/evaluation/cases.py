"""Typed, validated shapes of the labelled cases in ``eval/*.jsonl``: one model per suite."""

from __future__ import annotations

from typing import Literal

from pydantic import BaseModel, ConfigDict, Field, model_validator

from app.interview_schemas import MAX_QUESTIONS, MIN_QUESTIONS, Language
from app.resume_schemas import to_camel_case

PairLabel = Literal["match", "related", "unrelated"]
# One name, or a group of accepted alternatives such as ["İngilizce", "English"].
ExpectedTerm = str | list[str]


class EvaluationModel(BaseModel):
    model_config = ConfigDict(extra="forbid", alias_generator=to_camel_case, populate_by_name=True, frozen=True)


class EvaluationCase(EvaluationModel):
    id: str = Field(min_length=1, max_length=80, pattern=r"^[a-z0-9][a-z0-9-]*$")


class ResumeExpectation(EvaluationModel):
    full_name: str | None = None
    skills: list[ExpectedTerm] = Field(default_factory=list)
    languages: list[ExpectedTerm] = Field(default_factory=list)
    certifications: list[ExpectedTerm] = Field(default_factory=list)
    experience_count: int = Field(ge=0)
    education_count: int = Field(ge=0)


class ResumeCase(EvaluationCase):
    text: str = Field(min_length=1)
    expected: ResumeExpectation


class JobExpectation(EvaluationModel):
    required_skills: list[ExpectedTerm] = Field(default_factory=list)
    preferred_skills: list[ExpectedTerm] = Field(default_factory=list)
    minimum_experience_years: int | None = Field(default=None, ge=0)
    work_mode: Literal["onSite", "hybrid", "remote"] | None = None
    employment_type: Literal["fullTime", "partTime", "contract", "temporary", "internship"] | None = None


class JobCase(EvaluationCase):
    title: str = Field(min_length=1)
    description: str = Field(min_length=1)
    expected: JobExpectation


class EmbeddingPairCase(EvaluationCase):
    requirement: str = Field(min_length=1)
    evidence: str = Field(min_length=1)
    label: PairLabel


class Passage(EvaluationModel):
    id: str = Field(min_length=1)
    title: str = Field(default="Source", min_length=1)
    text: str = Field(min_length=1)


class RetrievalCase(EvaluationCase):
    query: str = Field(min_length=1)
    input_type: Literal["query", "question", "search"]
    passages: list[Passage] = Field(min_length=2)
    relevant: list[str] = Field(min_length=1)

    @model_validator(mode="after")
    def validate_relevant(self) -> RetrievalCase:
        ids = [passage.id for passage in self.passages]
        if len(set(ids)) != len(ids) or not set(self.relevant) <= set(ids):
            raise ValueError("passage ids must be unique and every relevant id must be a passage")
        return self


class AssistantCase(EvaluationCase):
    question: str = Field(min_length=1)
    sources: list[Passage] = Field(default_factory=list)
    # Empty when the sources do not answer the question: the assistant must not cite any of them.
    expected_citations: list[str] = Field(default_factory=list)

    @model_validator(mode="after")
    def validate_citations(self) -> AssistantCase:
        if not set(self.expected_citations) <= {source.id for source in self.sources}:
            raise ValueError("every expected citation must be a source id")
        return self

    @property
    def answerable(self) -> bool:
        return bool(self.expected_citations)


class InterviewCase(EvaluationCase):
    target_role: str = Field(min_length=1)
    job_description: str | None = None
    requirements: list[str] = Field(default_factory=list)
    question_count: int = Field(ge=MIN_QUESTIONS, le=MAX_QUESTIONS)
    language: Language


class InterviewFeedbackCase(EvaluationCase):
    target_role: str = Field(min_length=1)
    question: str = Field(min_length=1)
    answer: str = Field(min_length=1)
    job_context: str | None = None
    language: Language
    # Labels: a weak answer must get at least one improvement; a behavioral question gets a suggested structure.
    weak: bool
    behavioral: bool
    # Skills or experience the answer does not mention: feedback must not praise the candidate for them.
    absent_skills: list[str] = Field(default_factory=list)
