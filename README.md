# CareerPilot backend and local AI

CareerPilot is an AI-assisted career and talent platform. This repository currently develops the ABP backend and a separate local AI service. The user interface is a separately delivered module and is outside the current implementation scope.

## Current foundation

- .NET 10 / ABP 10.3.0 layered modular monolith with PostgreSQL
- Individual profile API with owner-scoped access and ABP permissions: experiences, education, skills, languages, certifications and job preferences
- Versioned privacy / AI-processing consents, onboarding status, account deactivation and personal data deletion
- Resume upload with a default resume, local AI parsing and reviewed, section-by-section import into the profile
- Personal and company jobs with local AI requirement extraction (reviewed draft), and application tracking
- Explainable resume–job matching: skill catalog, evidence passages, local embeddings in PostgreSQL/pgvector, configurable weights, unknown vs missing
- Multi-tenancy enabled; invite-based company membership is in progress, with platform-provisioned tenants and verified-email Owner invitations
- Python FastAPI service that proxies requests only to a configured local Ollama runtime
- Docker Compose for PostgreSQL, API, AI service, and private Ollama runtime

AI will not call paid external model APIs. The default model is `qwen3:4b` on Ollama (CPU-only, ~8 GB RAM VDS); `qwen3:1.7b` is the lighter fallback. Embeddings use `qwen3-embedding:0.6b`. Compose pulls both models on first start.

## Local start

1. Install .NET 10 SDK, Python 3.11 or 3.12, and Docker Compose.
2. Copy `.env.example` to `.env` and replace `POSTGRES_PASSWORD` with a long random secret.
3. Optionally change `LOCAL_LLM_MODEL` (default `qwen3:4b`) and the timeouts in `.env`.
4. Run `docker compose up --build`.

The API is bound to `127.0.0.1:5080`; AI and Ollama ports are only exposed on the Compose network. Configure a reverse proxy and HTTPS before public deployment. See [deployment notes](docs/DEPLOYMENT.md).

For direct AI service development:

```powershell
cd ai
python -m venv .venv
.\.venv\Scripts\Activate.ps1
python -m pip install -e ".[test]"
python -m pytest
$env:LOCAL_LLM_BASE_URL = 'http://127.0.0.1:11434'
$env:LOCAL_LLM_MODEL = 'qwen3:4b'
uvicorn app.main:app --reload --port 8000
```

## Documentation

- [Architecture](docs/ARCHITECTURE.md)
- [Reference ABP patterns](docs/REFERENCE_ARCHITECTURE.md)
- [Implementation plan](docs/IMPLEMENTATION_PLAN.md)
- [Open questions](docs/OPEN_QUESTIONS.md)
- [AI design](docs/AI_DESIGN.md)
- [API notes](docs/API.md)
- [Security notes](docs/SECURITY.md)
- [Deployment notes](docs/DEPLOYMENT.md)

Run the .NET tests with `dotnet test CareerPilot.slnx`.

This is an in-progress foundation, not a production-ready service. The single `Initial` migration has not yet been applied to PostgreSQL. Invitation email delivery, the legal consent texts, OCR, company-side candidate matching and RAG remain to be implemented; the embedding threshold has not yet been calibrated on the VDS. CI runs the .NET and Python tests, a migration/model check and the image builds (`.github/workflows/ci.yml`).
