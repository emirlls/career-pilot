"""The versioned prompts of the service and a fingerprint of their exact text and answer schema.

A report records both, so a comparison shows when two runs used different prompts. The JSON schema the answer is
constrained to is part of the fingerprint: it shapes the answer as much as the prompt does. The pinned fingerprints in
``tests/test_prompt_versions.py`` fail as soon as a prompt's text changes without a new version string.
"""

from __future__ import annotations

import hashlib
import json
from dataclasses import dataclass

from pydantic import BaseModel

from app import assistant_service, embedding_service, interview_service, job_service, resume_service, structured_chat
from app.answer_schema import answer_schema
from app.assistant_schemas import AssistantAnswer
from app.interview_schemas import InterviewFeedback, InterviewQuestionSet
from app.job_schemas import JobRequirements
from app.resume_answers import ResumeHistoryAnswer, ResumeOverviewAnswer


@dataclass(frozen=True)
class PromptVersion:
    version: str
    texts: tuple[str, ...]

    @property
    def fingerprint(self) -> str:
        digest = hashlib.sha256()
        for text in self.texts:
            digest.update(text.encode("utf-8"))
            digest.update(b"\x00")
        return digest.hexdigest()[:16]


def schema_text(model_type: type[BaseModel]) -> str:
    return json.dumps(answer_schema(model_type), sort_keys=True, ensure_ascii=False)


RESUME = PromptVersion(
    resume_service.PROMPT_VERSION,
    (
        resume_service.SYSTEM_PROMPT,
        resume_service.OVERVIEW_TASK,
        resume_service.HISTORY_TASK,
        structured_chat.REPAIR_PROMPT,
        schema_text(ResumeOverviewAnswer),
        schema_text(ResumeHistoryAnswer),
    ),
)
JOB_REQUIREMENTS = PromptVersion(
    job_service.PROMPT_VERSION,
    (job_service.SYSTEM_PROMPT, job_service.REPAIR_PROMPT, schema_text(JobRequirements)),
)
ASSISTANT = PromptVersion(
    assistant_service.PROMPT_VERSION,
    (
        assistant_service.SYSTEM_PROMPT,
        assistant_service.NO_SOURCES_NOTE,
        structured_chat.REPAIR_PROMPT,
        schema_text(AssistantAnswer),
    ),
)
INTERVIEW_QUESTIONS = PromptVersion(
    interview_service.QUESTIONS_PROMPT_VERSION,
    (interview_service.QUESTIONS_PROMPT, structured_chat.REPAIR_PROMPT, schema_text(InterviewQuestionSet)),
)
INTERVIEW_FEEDBACK = PromptVersion(
    interview_service.FEEDBACK_PROMPT_VERSION,
    (interview_service.FEEDBACK_PROMPT, structured_chat.REPAIR_PROMPT, schema_text(InterviewFeedback)),
)
# Stored vectors depend on the requirement instruction only: a new INPUT_VERSION makes the API re-embed them.
EMBEDDING_INPUT = PromptVersion(embedding_service.INPUT_VERSION, (embedding_service.QUERY_INSTRUCTION,))
# Question and search vectors are never stored; their instructions are versioned for evaluation only.
RETRIEVAL_INPUT = PromptVersion(
    embedding_service.RETRIEVAL_INPUT_VERSION,
    (embedding_service.QUERY_INSTRUCTION, embedding_service.QUESTION_INSTRUCTION, embedding_service.SEARCH_INSTRUCTION),
)

ALL = (RESUME, JOB_REQUIREMENTS, ASSISTANT, INTERVIEW_QUESTIONS, INTERVIEW_FEEDBACK, EMBEDDING_INPUT, RETRIEVAL_INPUT)
