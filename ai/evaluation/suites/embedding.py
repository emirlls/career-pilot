"""Embedding suites: requirement–evidence separation (calibrates the matching threshold) and passage retrieval
(the RAG step of the career assistant and the recruiter search)."""

from __future__ import annotations

import statistics
from dataclasses import dataclass
from typing import Any

from app.config import Settings
from app.embedding_schemas import EmbeddingRequest
from app.embedding_service import EmbeddingService
from app.ollama_client import OllamaClient
from evaluation import prompts
from evaluation.cases import EmbeddingPairCase, RetrievalCase
from evaluation.metrics import area_under_curve, best_threshold, dot, mean, precision_at, recall_at, reciprocal_rank
from evaluation.report import Metric
from evaluation.suites.base import Suite, metric

RECALL_DEPTH = 3


class _EmbeddingSuite(Suite):

    def __init__(self, client: OllamaClient, settings: Settings) -> None:
        super().__init__(client, settings)
        self._service = EmbeddingService(client)

    @property
    def model(self) -> str:
        return self._service.model

    async def _embed(self, input_type: str, inputs: list[str]) -> list[list[float]]:
        return await self._service.embed(EmbeddingRequest(input_type=input_type, inputs=inputs))


@dataclass(frozen=True)
class PairScore:
    label: str
    similarity: float


class EmbeddingPairSuite(_EmbeddingSuite):
    name = "embedding"
    dataset = "embedding"
    case_type = EmbeddingPairCase
    prompt = prompts.EMBEDDING_INPUT

    async def score(self, case: EmbeddingPairCase) -> PairScore:
        query = await self._embed("query", [case.requirement])
        document = await self._embed("document", [case.evidence])
        return PairScore(case.label, dot(query[0], document[0]))

    def describe(self, score: PairScore) -> dict[str, Any]:
        return {"label": score.label, "similarity": round(score.similarity, 4)}

    def summarize(self, scores: list[PairScore]) -> list[Metric]:
        by_label = {label: [s.similarity for s in scores if s.label == label] for label in ("match", "related", "unrelated")}
        threshold = best_threshold([(s.similarity, s.label == "match") for s in scores])
        return [
            metric("aucMatchVsRest", area_under_curve(by_label["match"], by_label["related"] + by_label["unrelated"])),
            metric("aucMatchVsRelated", area_under_curve(by_label["match"], by_label["related"])),
            metric("bestThresholdF1", None if threshold is None else threshold.f1),
            # The cut-off itself is a calibration value for Matching:SemanticThreshold, not a quality score.
            metric("bestThreshold", None if threshold is None else threshold.value, gated=False),
            metric("bestThresholdPrecision", None if threshold is None else threshold.precision, gated=False),
            *(
                metric(f"meanSimilarity{label.capitalize()}", statistics.fmean(values) if values else None, gated=False)
                for label, values in by_label.items()
            ),
        ]


@dataclass(frozen=True)
class RetrievalScore:
    ranked: list[str]
    relevant: set[str]


class RetrievalSuite(_EmbeddingSuite):
    name = "retrieval"
    dataset = "retrieval"
    case_type = RetrievalCase
    prompt = prompts.RETRIEVAL_INPUT

    async def score(self, case: RetrievalCase) -> RetrievalScore:
        query = await self._embed(case.input_type, [case.query])
        documents = await self._embed("document", [passage.text for passage in case.passages])
        similarities = {passage.id: dot(query[0], vector) for passage, vector in zip(case.passages, documents, strict=True)}
        ranked = sorted(similarities, key=lambda passage_id: similarities[passage_id], reverse=True)
        return RetrievalScore(ranked, set(case.relevant))

    def describe(self, score: RetrievalScore) -> dict[str, Any]:
        return {"ranked": score.ranked, "relevant": sorted(score.relevant)}

    def summarize(self, scores: list[RetrievalScore]) -> list[Metric]:
        return [
            metric("mrr", mean(reciprocal_rank(s.ranked, s.relevant) for s in scores)),
            metric("precisionAt1", mean(precision_at(s.ranked, s.relevant, 1) for s in scores)),
            metric(f"recallAt{RECALL_DEPTH}", mean(recall_at(s.ranked, s.relevant, RECALL_DEPTH) for s in scores)),
        ]
