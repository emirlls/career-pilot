"""Turns resume passages and job requirements into normalized vectors with the local embedding model."""

from __future__ import annotations

import math

from app.embedding_schemas import EMBEDDING_DIMENSIONS, EmbeddingRequest
from app.ollama_client import LocalModelBadResponse, OllamaClient

INPUT_VERSION = "requirement-query-v1"
# Question and search vectors are never stored, so their instructions do not invalidate INPUT_VERSION; this version
# only tells evaluation reports which retrieval instructions they measured.
RETRIEVAL_INPUT_VERSION = "question-search-v1"

# Qwen3 Embedding is instruction-aware: queries carry the task, documents are embedded as they are.
QUERY_INSTRUCTION = "Given a job requirement, retrieve resume passages that show the candidate meets it"
# Questions are embedded only to search and never stored, so this instruction does not change INPUT_VERSION.
QUESTION_INSTRUCTION = (
    "Given a user's career question, retrieve passages from their own resume, saved job postings and notes that help answer it"
)
# A recruiter's free-text search over a company's candidates; like questions, never stored.
SEARCH_INSTRUCTION = "Given a recruiter's search for a candidate, retrieve resume passages showing the candidate fits it"
INSTRUCTIONS = {"query": QUERY_INSTRUCTION, "question": QUESTION_INSTRUCTION, "search": SEARCH_INSTRUCTION}


def format_input(text: str, input_type: str) -> str:
    text = text.strip()
    instruction = INSTRUCTIONS.get(input_type)
    return f"Instruct: {instruction}\nQuery:{text}" if instruction else text


def normalize_vector(vector: list[float]) -> list[float]:
    """Validates one vector and scales it to unit length, so a dot product is the cosine similarity."""
    if len(vector) != EMBEDDING_DIMENSIONS:
        raise LocalModelBadResponse(
            f"Embedding model returned {len(vector)} dimensions instead of {EMBEDDING_DIMENSIONS}"
        )
    if not all(isinstance(value, (int, float)) and not isinstance(value, bool) and math.isfinite(value) for value in vector):
        raise LocalModelBadResponse("Embedding model returned a non-numeric value")

    norm = math.sqrt(sum(value * value for value in vector))
    if norm == 0:
        raise LocalModelBadResponse("Embedding model returned a zero vector")
    return [value / norm for value in vector]


class EmbeddingService:
    def __init__(self, client: OllamaClient) -> None:
        self._client = client

    @property
    def model(self) -> str:
        return self._client.embedding_model

    async def embed(self, request: EmbeddingRequest) -> list[list[float]]:
        texts = [format_input(text, request.input_type) for text in request.inputs]
        vectors = await self._client.embed(texts)
        if len(vectors) != len(texts):
            raise LocalModelBadResponse("Embedding model returned a different number of vectors")
        return [normalize_vector(vector) for vector in vectors]
