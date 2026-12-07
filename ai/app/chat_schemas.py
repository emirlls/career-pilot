from typing import Literal

from pydantic import BaseModel, Field, field_validator, model_validator

MAX_MESSAGE_CHARACTERS = 12_000
MAX_TOTAL_CHARACTERS = 24_000
MAX_MESSAGES = 32


class ChatMessage(BaseModel):
    # The API sends only user and assistant turns; the system prompt is owned by this service.
    role: Literal["user", "assistant"]
    content: str = Field(min_length=1, max_length=MAX_MESSAGE_CHARACTERS)

    @field_validator("content")
    @classmethod
    def validate_content(cls, value: str) -> str:
        if not value.strip():
            raise ValueError("content cannot be blank")
        return value


class ChatRequest(BaseModel):
    messages: list[ChatMessage] = Field(min_length=1, max_length=MAX_MESSAGES)
    temperature: float = Field(default=0.2, ge=0, le=1)

    @model_validator(mode="after")
    def validate_total_content(self) -> "ChatRequest":
        if sum(len(message.content) for message in self.messages) > MAX_TOTAL_CHARACTERS:
            raise ValueError(f"combined message content cannot exceed {MAX_TOTAL_CHARACTERS} characters")
        return self


class ChatResponse(BaseModel):
    model: str
    content: str
