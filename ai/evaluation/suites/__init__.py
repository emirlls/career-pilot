"""The registered suites, by the name used on the command line and in reports."""

from __future__ import annotations

from evaluation.suites.assistant import AssistantSuite
from evaluation.suites.base import Suite
from evaluation.suites.embedding import EmbeddingPairSuite, RetrievalSuite
from evaluation.suites.interview import InterviewFeedbackSuite, InterviewQuestionsSuite
from evaluation.suites.job import JobRequirementsSuite
from evaluation.suites.resume import ResumeSuite

SUITES: dict[str, type[Suite]] = {
    suite.name: suite
    for suite in (
        ResumeSuite,
        JobRequirementsSuite,
        EmbeddingPairSuite,
        RetrievalSuite,
        AssistantSuite,
        InterviewQuestionsSuite,
        InterviewFeedbackSuite,
    )
}

__all__ = ["SUITES", "Suite"]
