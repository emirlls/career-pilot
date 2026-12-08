"""CareerPilot local AI service: chat, resume parsing, job requirement extraction and embeddings on free,
self-hosted models (Ollama).

Status codes are part of the contract with the .NET API: 503/504/502 are retried there, 413/415/422 are not.
"""

from __future__ import annotations

import asyncio
from contextlib import asynccontextmanager
from typing import Annotated

from fastapi import Depends, FastAPI, File, HTTPException, Request, Response, UploadFile, status
from fastapi.responses import JSONResponse
from starlette.concurrency import run_in_threadpool

from app.chat_schemas import ChatRequest, ChatResponse
from app.config import Settings, get_settings
from app.embedding_schemas import EMBEDDING_DIMENSIONS, EmbeddingModelInfo, EmbeddingRequest, EmbeddingResponse
from app.embedding_service import INPUT_VERSION as EMBEDDING_INPUT_VERSION
from app.embedding_service import EmbeddingService
from app.job_schemas import JobRequirementsRequest, JobRequirementsResponse
from app.job_service import PROMPT_VERSION as JOB_PROMPT_VERSION
from app.job_service import JobRequirementsService
from app.ollama_client import LocalModelError, LocalModelTimeout, OllamaClient
from app.resume_parser import MAX_RESUME_BYTES, SUPPORTED_EXTENSIONS, ResumeExtractionError, extract_resume_text
from app.resume_schemas import ParsedResumeResponse
from app.resume_service import PROMPT_VERSION, ResumeService

EXTRACTION_TIMEOUT_SECONDS = 30
CHAT_SYSTEM_PROMPT = """You are CareerPilot's career assistant. Answer in the language of the user's last message.
Be concise and practical. Never claim to have done something outside this conversation."""


@asynccontextmanager
async def lifespan(app: FastAPI):
    settings = get_settings()
    client = OllamaClient(settings)
    app.state.settings = settings
    app.state.client = client
    app.state.resume_service = ResumeService(client, settings.max_prompt_characters)
    app.state.job_service = JobRequirementsService(client, settings.max_prompt_characters)
    app.state.embedding_service = EmbeddingService(client)
    try:
        yield
    finally:
        await client.close()


app = FastAPI(title="CareerPilot Local AI", version="0.3.0", lifespan=lifespan)


def settings_dependency(request: Request) -> Settings:
    return request.app.state.settings


def client_dependency(request: Request) -> OllamaClient:
    return request.app.state.client


def resume_service_dependency(request: Request) -> ResumeService:
    return request.app.state.resume_service


def job_service_dependency(request: Request) -> JobRequirementsService:
    return request.app.state.job_service


def embedding_service_dependency(request: Request) -> EmbeddingService:
    return request.app.state.embedding_service


@app.exception_handler(LocalModelError)
async def local_model_error_handler(_: Request, error: LocalModelError) -> JSONResponse:
    return JSONResponse(status_code=error.status_code, content={"detail": error.detail})


async def within_deadline(settings: Settings, operation):
    try:
        async with asyncio.timeout(settings.timeout_seconds):
            return await operation
    except TimeoutError as exception:
        raise LocalModelTimeout("Local model request timed out") from exception


@app.get("/health/live")
async def live() -> dict[str, str]:
    return {"status": "healthy"}


@app.get("/health/ready")
async def ready(response: Response, client: Annotated[OllamaClient, Depends(client_dependency)]) -> dict[str, object]:
    missing = await client.missing_models()
    if missing:
        response.status_code = status.HTTP_503_SERVICE_UNAVAILABLE
    return {
        "status": "not_ready" if missing else "ready",
        "runtime": "local-ollama",
        "model": client.model,
        "embeddingModel": client.embedding_model,
        "missingModels": missing,
    }


@app.post("/v1/chat", response_model=ChatResponse)
async def chat(
    request: ChatRequest,
    settings: Annotated[Settings, Depends(settings_dependency)],
    client: Annotated[OllamaClient, Depends(client_dependency)],
) -> ChatResponse:
    messages = [{"role": "system", "content": CHAT_SYSTEM_PROMPT}]
    messages += [message.model_dump() for message in request.messages]

    content = await within_deadline(settings, client.chat(messages, temperature=request.temperature))
    return ChatResponse(model=client.model, content=content)


@app.post("/v1/resumes/parse", response_model=ParsedResumeResponse, response_model_by_alias=True)
async def parse_resume(
    settings: Annotated[Settings, Depends(settings_dependency)],
    service: Annotated[ResumeService, Depends(resume_service_dependency)],
    file: UploadFile = File(...),
) -> ParsedResumeResponse:
    file_name = file.filename or ""
    if file_name.rpartition(".")[2].lower() not in SUPPORTED_EXTENSIONS:
        raise HTTPException(status_code=status.HTTP_415_UNSUPPORTED_MEDIA_TYPE, detail="Unsupported resume format")

    content = await file.read(MAX_RESUME_BYTES + 1)
    if not content:
        raise HTTPException(status_code=status.HTTP_422_UNPROCESSABLE_ENTITY, detail="Resume is empty")
    if len(content) > MAX_RESUME_BYTES:
        raise HTTPException(status_code=status.HTTP_413_REQUEST_ENTITY_TOO_LARGE, detail="Resume is too large")

    try:
        async with asyncio.timeout(EXTRACTION_TIMEOUT_SECONDS):
            extracted_text = await run_in_threadpool(extract_resume_text, file_name, content)
    except TimeoutError as exception:
        raise HTTPException(status_code=422, detail="Resume extraction timed out") from exception
    except ResumeExtractionError as exception:
        raise HTTPException(status_code=422, detail=str(exception)) from exception

    parsed_resume = await within_deadline(settings, service.parse(extracted_text))
    return ParsedResumeResponse(
        model=service.model,
        prompt_version=PROMPT_VERSION,
        extracted_text=extracted_text,
        parsed_resume=parsed_resume,
    )


@app.post("/v1/jobs/requirements", response_model=JobRequirementsResponse, response_model_by_alias=True)
async def extract_job_requirements(
    request: JobRequirementsRequest,
    settings: Annotated[Settings, Depends(settings_dependency)],
    service: Annotated[JobRequirementsService, Depends(job_service_dependency)],
) -> JobRequirementsResponse:
    requirements = await within_deadline(settings, service.extract(request))
    return JobRequirementsResponse(model=service.model, prompt_version=JOB_PROMPT_VERSION, requirements=requirements)


@app.get("/v1/embeddings/info", response_model=EmbeddingModelInfo, response_model_by_alias=True)
async def embedding_info(service: Annotated[EmbeddingService, Depends(embedding_service_dependency)]) -> EmbeddingModelInfo:
    """What vectors made now are made with, without running the model: the API checks its stored vectors against it."""
    return EmbeddingModelInfo(model=service.model, input_version=EMBEDDING_INPUT_VERSION, dimensions=EMBEDDING_DIMENSIONS)


@app.post("/v1/embeddings", response_model=EmbeddingResponse, response_model_by_alias=True)
async def embed(
    request: EmbeddingRequest,
    settings: Annotated[Settings, Depends(settings_dependency)],
    service: Annotated[EmbeddingService, Depends(embedding_service_dependency)],
) -> EmbeddingResponse:
    embeddings = await within_deadline(settings, service.embed(request))
    return EmbeddingResponse(
        model=service.model,
        input_version=EMBEDDING_INPUT_VERSION,
        dimensions=EMBEDDING_DIMENSIONS,
        embeddings=embeddings,
    )
