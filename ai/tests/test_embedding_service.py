import math

import pytest
from pydantic import ValidationError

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
