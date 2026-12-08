"""Measures how well the embedding model separates matching resume evidence from related and unrelated text.

The labelled pairs in ``eval/requirement_evidence_pairs.jsonl`` are synthetic (no real person or company). Run it
against the runtime that serves the model, for example on the VDS through an SSH tunnel:

    LOCAL_LLM_BASE_URL=http://127.0.0.1:11434 python -m app.embedding_evaluation eval/requirement_evidence_pairs.jsonl

The report (AUC, the F1-best threshold and latency) is how the API's semantic threshold
(``Matching:SemanticThreshold``) is chosen; re-run it whenever the model or the input version changes.
"""

from __future__ import annotations

import argparse
import asyncio
import json
import statistics
import time
from dataclasses import dataclass
from pathlib import Path

from app.config import load_settings
from app.embedding_schemas import EmbeddingRequest
from app.embedding_service import INPUT_VERSION, EmbeddingService
from app.ollama_client import OllamaClient

LABELS = ("match", "related", "unrelated")


@dataclass(frozen=True)
class LabelledPair:
    requirement: str
    evidence: str
    label: str


@dataclass(frozen=True)
class ScoredPair:
    pair: LabelledPair
    similarity: float


def load_pairs(path: Path) -> list[LabelledPair]:
    pairs = []
    for number, line in enumerate(path.read_text(encoding="utf-8").splitlines(), start=1):
        if not line.strip():
            continue
        item = json.loads(line)
        if item.get("label") not in LABELS or not item.get("requirement") or not item.get("evidence"):
            raise ValueError(f"line {number}: requirement, evidence and a label of {LABELS} are required")
        pairs.append(LabelledPair(item["requirement"], item["evidence"], item["label"]))
    return pairs


def dot(left: list[float], right: list[float]) -> float:
    return sum(a * b for a, b in zip(left, right, strict=True))


def area_under_curve(positives: list[float], negatives: list[float]) -> float | None:
    """Probability that a positive pair scores above a negative one (ties count half)."""
    if not positives or not negatives:
        return None
    wins = sum(1.0 if p > n else 0.5 if p == n else 0.0 for p in positives for n in negatives)
    return wins / (len(positives) * len(negatives))


def best_threshold(scored: list[ScoredPair]) -> dict[str, float] | None:
    """The similarity cut-off with the highest F1 for "match" against everything else."""
    best: dict[str, float] | None = None
    for candidate in sorted({item.similarity for item in scored}):
        predicted = [item for item in scored if item.similarity >= candidate]
        true_positives = sum(1 for item in predicted if item.pair.label == "match")
        positives = sum(1 for item in scored if item.pair.label == "match")
        if not predicted or not positives or not true_positives:
            continue
        precision = true_positives / len(predicted)
        recall = true_positives / positives
        f1 = 2 * precision * recall / (precision + recall)
        if best is None or f1 > best["f1"]:
            best = {"threshold": round(candidate, 4), "precision": round(precision, 4), "recall": round(recall, 4), "f1": round(f1, 4)}
    return best


def build_report(scored: list[ScoredPair], latencies: list[float], model: str) -> dict[str, object]:
    by_label = {label: [item.similarity for item in scored if item.pair.label == label] for label in LABELS}
    auc_all = area_under_curve(by_label["match"], by_label["related"] + by_label["unrelated"])
    auc_related = area_under_curve(by_label["match"], by_label["related"])
    return {
        "model": model,
        "inputVersion": INPUT_VERSION,
        "pairs": len(scored),
        "meanSimilarity": {label: round(statistics.fmean(values), 4) for label, values in by_label.items() if values},
        "aucMatchVsRest": None if auc_all is None else round(auc_all, 4),
        "aucMatchVsRelated": None if auc_related is None else round(auc_related, 4),
        "bestThreshold": best_threshold(scored),
        "latencySeconds": {
            "calls": len(latencies),
            "p50": round(statistics.median(latencies), 3) if latencies else None,
            "p95": round(sorted(latencies)[max(0, int(len(latencies) * 0.95) - 1)], 3) if latencies else None,
        },
    }


async def evaluate(service: EmbeddingService, pairs: list[LabelledPair]) -> dict[str, object]:
    latencies: list[float] = []

    async def timed(request: EmbeddingRequest) -> list[list[float]]:
        started = time.perf_counter()
        vectors = await service.embed(request)
        latencies.append(time.perf_counter() - started)
        return vectors

    scored = []
    for pair in pairs:
        query = await timed(EmbeddingRequest(input_type="query", inputs=[pair.requirement]))
        document = await timed(EmbeddingRequest(input_type="document", inputs=[pair.evidence]))
        scored.append(ScoredPair(pair, dot(query[0], document[0])))
    return build_report(scored, latencies, service.model)


async def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("dataset", type=Path)
    arguments = parser.parse_args()

    client = OllamaClient(load_settings())
    try:
        report = await evaluate(EmbeddingService(client), load_pairs(arguments.dataset))
    finally:
        await client.close()
    print(json.dumps(report, ensure_ascii=False, indent=2))


if __name__ == "__main__":
    asyncio.run(main())
