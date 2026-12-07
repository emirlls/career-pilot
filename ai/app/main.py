from contextlib import asynccontextmanager
import httpx
from fastapi import FastAPI, HTTPException, Response, status
from pydantic import BaseModel, Field, field_validator, model_validator

from app.config import get_settings


class ChatMessage(BaseModel):
    role: str
    content: str = Field(min_length=1, max_length=12000)

    @field_validator("role")
    @classmethod
    def validate_role(cls, value: str) -> str:
        if value not in {"system", "user", "assistant"}:
            raise ValueError("role must be system, user, or assistant")
        return value

    @field_validator("content")
    @classmethod
    def validate_content(cls, value: str) -> str:
        if not value.strip():
            raise ValueError("content cannot be blank")
        return value


class ChatRequest(BaseModel):
    messages: list[ChatMessage] = Field(min_length=1, max_length=32)
    temperature: float = Field(default=0.2, ge=0, le=1)

    @model_validator(mode="after")
    def validate_total_content(self) -> "ChatRequest":
        if sum(len(message.content) for message in self.messages) > 24000:
            raise ValueError("combined message content cannot exceed 24000 characters")
        return self


class ChatResponse(BaseModel):
    model: str
    content: str


@asynccontextmanager
async def lifespan(_: FastAPI):
    get_settings()
    yield


app = FastAPI(title="CareerPilot Local AI", version="0.1.0", lifespan=lifespan)


@app.get("/health/live")
async def live() -> dict[str, str]:
    return {"status": "healthy"}


@app.get("/health/ready")
async def ready(response: Response) -> dict[str, str | None]:
    settings = get_settings()
    if settings.local_llm_model is None:
        response.status_code = status.HTTP_503_SERVICE_UNAVAILABLE
        return {"status": "not_ready", "runtime": "local-ollama", "model": None}

    try:
        async with httpx.AsyncClient(timeout=min(settings.local_llm_timeout_seconds, 5)) as client:
            runtime_response = await client.get(f"{settings.local_llm_base_url}/api/tags")
            runtime_response.raise_for_status()
        payload = runtime_response.json()
        models = payload.get("models", []) if isinstance(payload, dict) else []
        available = any(
            isinstance(model, dict) and model.get("name") == settings.local_llm_model
            for model in models
        )
    except (httpx.HTTPError, ValueError, TypeError):
        available = False

    if not available:
        response.status_code = status.HTTP_503_SERVICE_UNAVAILABLE
    return {
        "status": "ready" if available else "not_ready",
        "runtime": "local-ollama",
        "model": settings.local_llm_model,
    }


@app.post("/v1/chat", response_model=ChatResponse)
async def chat(request: ChatRequest) -> ChatResponse:
    settings = get_settings()
    if settings.local_llm_model is None:
        raise HTTPException(status_code=503, detail="Local model is not configured")

    payload = {
        "model": settings.local_llm_model,
        "messages": [message.model_dump() for message in request.messages],
        "stream": False,
        "options": {"temperature": request.temperature},
    }

    try:
        async with httpx.AsyncClient(timeout=settings.local_llm_timeout_seconds) as client:
            response = await client.post(f"{settings.local_llm_base_url}/api/chat", json=payload)
            response.raise_for_status()
    except httpx.TimeoutException as exc:
        raise HTTPException(status_code=504, detail="Local model request timed out") from exc
    except httpx.HTTPStatusError as exc:
        raise HTTPException(status_code=502, detail="Local model runtime returned an error") from exc
    except httpx.HTTPError as exc:
        raise HTTPException(status_code=503, detail="Local model runtime is unavailable") from exc

    try:
        data = response.json()
    except ValueError as exc:
        raise HTTPException(status_code=502, detail="Local model returned invalid JSON") from exc
    message = data.get("message") if isinstance(data, dict) else None
    content = message.get("content") if isinstance(message, dict) else None
    if not isinstance(content, str) or not content.strip():
        raise HTTPException(status_code=502, detail="Local model returned an invalid response")

    return ChatResponse(model=settings.local_llm_model, content=content)
