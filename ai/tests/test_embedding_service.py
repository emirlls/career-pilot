import math

import pytest
from pydantic import ValidationError

from app.embedding_evaluation import LabelledPair, ScoredPair, area_under_curve, best_threshold, build_report, load_pairs
from app.embedding_schemas import EMBEDDING_DIMENSIONS, MAX_INPUTS, EmbeddingRequest
from app.embedding_service import EmbeddingService, format_input, normalize_vector
from app.ollama_client import LocalModelBadResponse
from tests.conftest import FakeOllama, ollama_embeddings, unit_vector


def test_queries_carry_the_task_instruction_and_documents_do_not() -> None:
    assert format_input(" Kubernetes ", "query").startswith("Instruct: ")
    assert format_input(" Kubernetes ", "query").endswith("\nQuery:Kubernetes")
    assert format_input(" Docker ile dağıtım ", "document") == "Docker ile dağıtım"


async def test_vectors_are_returned_in_order_and_normalized(make_client) -> None:
    fake = FakeOllama(ollama_embeddings(unit_vector(0, scale=3.0), unit_vector(1, scale=0.5)))

    vectors = await EmbeddingService(make_client(fake)).embed(EmbeddingRequest(input_type="document", inputs=["a", "b"]))

    assert [len(vector) for vector in vectors] == [EMBEDDING_DIMENSIONS, EMBEDDING_DIMENSIONS]
    assert vectors[0][0] == pytest.approx(1.0)
    assert vectors[1][1] == pytest.approx(1.0)
    assert fake.requests[0]["input"] == ["a", "b"]


@pytest.mark.parametrize(
    "vector",
    [[1.0] * (EMBEDDING_DIMENSIONS - 1), [0.0] * EMBEDDING_DIMENSIONS, [math.nan] + [1.0] * (EMBEDDING_DIMENSIONS - 1)],
)
def test_wrong_sized_zero_or_non_finite_vectors_are_rejected(vector: list[float]) -> None:
    with pytest.raises(LocalModelBadResponse):
        normalize_vector(vector)


async def test_a_missing_vector_is_a_bad_response(make_client) -> None:
    fake = FakeOllama(ollama_embeddings(unit_vector(0)))

    with pytest.raises(LocalModelBadResponse):
        await EmbeddingService(make_client(fake)).embed(EmbeddingRequest(input_type="query", inputs=["a", "b"]))


@pytest.mark.parametrize(
    "payload",
    [
        {"inputType": "query", "inputs": []},
        {"inputType": "query", "inputs": ["  "]},
        {"inputType": "query", "inputs": ["x" * 2_001]},
        {"inputType": "query", "inputs": ["x"] * (MAX_INPUTS + 1)},
        {"inputType": "passage", "inputs": ["x"]},
    ],
)
def test_invalid_requests_are_refused(payload: dict) -> None:
    with pytest.raises(ValidationError):
        EmbeddingRequest.model_validate(payload)


def test_auc_counts_ties_as_half() -> None:
    assert area_under_curve([0.9, 0.8], [0.1, 0.8]) == pytest.approx(0.875)
    assert area_under_curve([], [0.1]) is None


def test_the_best_threshold_maximizes_f1_for_matches() -> None:
    def scored(label: str, similarity: float) -> ScoredPair:
        return ScoredPair(LabelledPair("r", "e", label), similarity)

    pairs = [scored("match", 0.9), scored("match", 0.7), scored("related", 0.6), scored("unrelated", 0.2)]

    assert best_threshold(pairs) == {"threshold": 0.7, "precision": 1.0, "recall": 1.0, "f1": 1.0}
    report = build_report(pairs, [0.1, 0.3], "qwen3-embedding:0.6b")
    assert report["aucMatchVsRest"] == 1.0
    assert report["meanSimilarity"] == {"match": 0.8, "related": 0.6, "unrelated": 0.2}


def test_the_shipped_dataset_is_balanced_and_valid() -> None:
    from pathlib import Path

    pairs = load_pairs(Path(__file__).parent.parent / "eval" / "requirement_evidence_pairs.jsonl")

    counts = {label: sum(1 for pair in pairs if pair.label == label) for label in ("match", "related", "unrelated")}
    assert counts == {"match": 14, "related": 14, "unrelated": 14}
