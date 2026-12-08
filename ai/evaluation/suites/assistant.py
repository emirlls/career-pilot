"""Career assistant grounding: does the answer cite the right sources, and none when they do not answer it?"""

from __future__ import annotations

from dataclasses import dataclass
from typing import Any

from app.assistant_schemas import AssistantRequest, AssistantSource
from app.assistant_service import AssistantService
from app.config import Settings
from app.ollama_client import OllamaClient
from evaluation import prompts
from evaluation.cases import AssistantCase
from evaluation.metrics import SetCounts, compare_sets, mean, sum_counts
from evaluation.report import Metric
from evaluation.suites.base import Suite, metric


@dataclass(frozen=True)
class AssistantScore:
    answerable: bool
    grounded: bool
    citations: list[str]
    expected: list[str]
    counts: SetCounts


class AssistantSuite(Suite[AssistantCase, AssistantScore]):
    name = "assistant"
    dataset = "assistant"
    case_type = AssistantCase
    prompt = prompts.ASSISTANT

    def __init__(self, client: OllamaClient, settings: Settings) -> None:
        super().__init__(client, settings)
        self._service = AssistantService(client, settings.max_prompt_characters)

    async def score(self, case: AssistantCase) -> AssistantScore:
        request = AssistantRequest(
            question=case.question,
            sources=[AssistantSource(id=source.id, title=source.title, text=source.text) for source in case.sources],
        )
        answer, grounded = await self._service.answer(request)
        return AssistantScore(
            answerable=case.answerable,
            grounded=grounded,
            citations=answer.citations,
            expected=case.expected_citations,
            counts=compare_sets(answer.citations, case.expected_citations),
        )

    def describe(self, score: AssistantScore) -> dict[str, Any]:
        return {
            "answerable": score.answerable,
            "grounded": score.grounded,
            "citations": score.citations,
            "expected": score.expected,
        }

    def summarize(self, scores: list[AssistantScore]) -> list[Metric]:
        answerable = [score for score in scores if score.answerable]
        unanswerable = [score for score in scores if not score.answerable]
        counts = sum_counts(score.counts for score in answerable)
        return [
            metric("groundedRate", mean(float(score.grounded) for score in answerable)),
            metric("citationPrecision", counts.precision),
            metric("citationRecall", counts.recall),
            # Citing an unrelated source makes an answer look backed by the user's documents when it is not.
            metric("abstentionRate", mean(float(not score.citations) for score in unanswerable)),
        ]
