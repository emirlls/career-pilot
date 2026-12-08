from typing import Literal

from pydantic import Field, field_validator

from app.resume_schemas import ResumeModel

# Fixed by the API's vector column (pgvector vector(1024)); another model must produce the same size.
EMBEDDING_DIMENSIONS = 1024
MAX_INPUTS = 64
MAX_INPUT_CHARACTERS = 2_000


class EmbeddingRequest(ResumeModel):
    # query: a job requirement to look for; question: a user's career question; document: a passage to search.
    input_type: Literal["query", "question", "search", "document"]
    inputs: list[str] = Field(min_length=1, max_length=MAX_INPUTS)

    @field_validator("inputs")
    @classmethod
    def validate_inputs(cls, values: list[str]) -> list[str]:
        if any(not value.strip() or len(value) > MAX_INPUT_CHARACTERS for value in values):
            raise ValueError(f"inputs must be non-blank and at most {MAX_INPUT_CHARACTERS} characters")
        return values


class EmbeddingModelInfo(ResumeModel):
    model: str
    input_version: str
    dimensions: int


class EmbeddingResponse(ResumeModel):
    model: str
    # Changes whenever the text sent to the model changes (instruction, prefixes); stored vectors of another
    # input version or model are not comparable and are recomputed by the API.
    input_version: str
    dimensions: int
    embeddings: list[list[float]]
