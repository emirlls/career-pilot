# CareerPilot – Backend and Local AI Service

CareerPilot is an AI-assisted recruitment and career platform that brings companies and job seekers together. Job seekers analyse their resume, see how well they fit a position and prepare for interviews. Companies publish jobs, score applicants against the requirements and get candidates suggested from their talent pool. The AI never makes the decision. It presents every assessment with its reasoning, so a person can decide.

Live: **https://careerpilot.com.tr**

This repository contains the **ABP backend** and the **local AI service**. The web client lives in a separate repository: [career-pilot-ui](https://github.com/emirlls/career-pilot-ui).

![Match report](docs/screenshots/match-report.png)

## What it does

**For job seekers**
- Uploads a resume (PDF/DOCX). The local model extracts skills, experience, education and languages, quoting evidence from the document. The user reviews the draft and imports it into the profile section by section.
- Scores fit with saved or published jobs out of 100. The report shows matched, semantically close and missing requirements, each with its reasoning. A score is computed once and reused while the resume analysis and the requirements are unchanged.
- Offers a career assistant that answers questions from the user's own resumes, saved jobs and notes (RAG) and cites its sources.
- Runs interview practice tailored to a job, with feedback on every answer.
- Tracks applications stage by stage on a board and shows an overview dashboard.

**For companies**
- Keeps each company's jobs, candidates and team separate (multi-tenancy). Members join through e-mail invitations with role-based permissions.
- Publishes jobs whose requirements are drafted by AI from the job description.
- Scores pipeline applicants with AI. The score is stored per candidate and recomputed only when the approved resume or the requirements change.
- Suggests candidates from the talent pool for a job and supports evidence-based search with explained results.

**Platform**
- Versioned privacy and AI-processing consents, account deactivation and personal data deletion (KVKK).
- Live updates over Server-Sent Events when long-running AI work finishes.

| Resume analysis | Fit score on a published job |
|---|---|
| ![Resume analysis](docs/screenshots/resume-analysis.png) | ![Fit score on a published job](docs/screenshots/opening-fit-score.png) |
| **Career assistant (RAG)** | **Company pipeline with AI scores** |
| ![Career assistant](docs/screenshots/career-assistant.png) | ![Company pipeline](docs/screenshots/company-pipeline.png) |

![Suggested candidates for a job](docs/screenshots/suggested-candidates.png)

## Architecture

```mermaid
flowchart LR
    UI["Web client<br/>React 19 (separate repo)"]
    NGINX["nginx + Cloudflare<br/>TLS, routing, rate limits"]
    subgraph Server["Docker Compose on a CPU-only VDS"]
        API["CareerPilot API<br/>.NET 10 · ABP 10.3<br/>OpenIddict · background workers · SSE"]
        AI["AI service<br/>Python · FastAPI<br/>prompts · JSON schemas · grounding"]
        OLLAMA["Ollama<br/>qwen3:4b-instruct (LLM)<br/>qwen3-embedding:0.6b"]
        PG[("PostgreSQL 17<br/>+ pgvector")]
        BLOB[("Blob storage<br/>resume files")]
    end
    UI -->|HTTPS · REST · SSE| NGINX --> API
    API -->|private network| AI --> OLLAMA
    API --> PG
    API --> BLOB
```

- **API (ABP, layered DDD):** business rules, authorization, multi-tenancy, persistence and queues. It decides what data reaches the model and where results go.
- **AI service (FastAPI):** knows how to talk to the model: prompts, JSON-schema constrained output, one repair attempt and grounding checks. It has no database access and stores nothing.
- **Ollama:** runs the open-source models locally. No paid or external AI API is called; resumes never leave the server.
- **PostgreSQL + pgvector:** relational data and embedding vectors (`vector(1024)`, HNSW cosine index), always filtered by owner and tenant.

### Backend layers

```mermaid
flowchart TB
    HOST["host/CareerPilot.HttpApi.Host<br/>startup · OpenIddict · pgvector model · migrations"]
    HTTPAPI["CareerPilot.HttpApi<br/>controllers · exception → HTTP mapping"]
    APP["CareerPilot.Application<br/>app services · AI providers · workers · RAG retriever"]
    CONTRACTS["CareerPilot.Application.Contracts<br/>DTOs · service interfaces · permissions"]
    DOMAIN["CareerPilot.Domain<br/>entities · domain managers · match calculator"]
    SHARED["CareerPilot.Domain.Shared<br/>constants · enums · localization"]
    EF["CareerPilot.EntityFrameworkCore<br/>DbContext · repositories · configurations"]
    HOST --> HTTPAPI --> CONTRACTS
    HOST --> APP --> CONTRACTS --> SHARED
    APP --> DOMAIN --> SHARED
    HOST --> EF --> DOMAIN
```

### How the AI work flows

1. A request creates a record (`AiTask`, `ResumeParse`, `JobMatch`) and returns at once.
2. A background worker claims the record in a short transaction. It calls the model outside any transaction, because inference takes minutes on a CPU, and stores the result in another transaction.
3. Transient failures retry with exponential backoff, up to three attempts. Stuck records are picked up again.
4. A model gate gives interactive work, such as assistant questions, priority over background work.
5. The user is notified over SSE.

**AI techniques in use**
- **LLM structured output:** responses are constrained to a JSON schema and validated with Pydantic. If validation fails, the model gets one repair attempt.
- **Grounding:** values that are not found in the source text are dropped, and evidence is quoted word for word from the document.
- **Embeddings:** resumes are split into short, masked passages, and each passage is embedded on its own.
- **Explainable hybrid scoring:** requirements are checked against a skill catalog, then by exact mention, semantic similarity and related skills, with configurable weights. Unknown requirements are kept out of the score.
- **RAG with citations:** the assistant answers with source citations. It falls back to lexical search when the embedding model is unavailable.
- **Prompt versioning and evaluation:** prompts carry a version. An offline harness (`ai/evaluation`) runs synthetic, hand-labelled datasets and reports P/R/F1, AUC and MRR.

## Repository layout

```
src/        ABP layers (Domain.Shared, Domain, Application.Contracts, Application, EntityFrameworkCore, HttpApi)
host/       CareerPilot.HttpApi.Host – the runnable API and its migrations
test/       Domain and Application tests (xUnit, Shouldly, SQLite)
ai/         Python AI service (app/), its tests (tests/), evaluation harness (evaluation/) and datasets (eval/)
deploy/     production Compose file, server setup, nginx configuration and deploy script
```

## Tech stack

| Area | Technologies |
|---|---|
| Backend | .NET 10, ABP Framework 10.3, EF Core, OpenIddict, FluentValidation, Mapperly, Serilog |
| Data | PostgreSQL 17, pgvector, ABP Blob Storing |
| AI | Python, FastAPI, Pydantic, Ollama, Qwen3 4B Instruct, Qwen3-Embedding 0.6B |
| Infrastructure | Docker Compose, nginx, Cloudflare |
| Tests | xUnit, Shouldly, NSubstitute, pytest |

## Local start

1. Install the .NET 10 SDK, Python 3.11 or 3.12 and Docker Compose.
2. Copy `.env.example` to `.env` and set `POSTGRES_PASSWORD` to a long random secret.
3. Run `docker compose up --build`. Compose pulls both models on first start.

The API listens on `127.0.0.1:5080`; the AI service and Ollama are reachable only on the Compose network.

AI service development:

```powershell
cd ai
python -m venv .venv
.\.venv\Scripts\Activate.ps1
python -m pip install -e ".[test]"
python -m pytest
```

## Tests

```powershell
dotnet test CareerPilot.slnx
```

## Deployment

The stack runs on a CPU-only VDS behind nginx and Cloudflare. `deploy/deploy.sh api` builds the API and AI images on the server and restarts the stack. `deploy/deploy.sh web` builds and publishes the web client. Because there is no GPU, AI operations can take a few minutes. They run in the background, and the user is notified when they finish.
