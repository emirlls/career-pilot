# CareerPilot backend and local AI

CareerPilot is an AI-assisted career and talent platform. This repository currently develops the ABP backend and a separate local AI service. The user interface is a separately delivered module and is outside the current implementation scope.

## Current foundation

- .NET 10 / ABP 10.3.0 layered modular monolith with PostgreSQL
- Individual profile API with owner-scoped access and ABP permissions
- Multi-tenancy enabled; invite-based company membership is in progress, with platform-provisioned tenants and verified-email Owner invitations
- Python FastAPI service that proxies requests only to a configured local Ollama runtime
- Docker Compose for PostgreSQL, API, AI service, and private Ollama runtime

AI will not call paid external model APIs. The model and quantization are intentionally unset until the target VDS hardware is known and measured.

## Local start

1. Install .NET 10 SDK, Python 3.11 or 3.12, and Docker Compose.
2. Copy `.env.example` to `.env` and replace `POSTGRES_PASSWORD` with a long random secret.
3. Set `LOCAL_LLM_MODEL` to a model already present in the Ollama volume. The value is intentionally blank by default; chat remains unavailable until configured.
4. Run `docker compose up --build`.

The API is bound to `127.0.0.1:5080`; AI and Ollama ports are only exposed on the Compose network. Configure a reverse proxy and HTTPS before public deployment. See [deployment notes](docs/DEPLOYMENT.md).

For direct AI service development:

```powershell
cd ai
python -m venv .venv
.\.venv\Scripts\Activate.ps1
python -m pip install -e .
$env:LOCAL_LLM_BASE_URL = 'http://127.0.0.1:11434'
$env:LOCAL_LLM_MODEL = 'your-installed-model'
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

This is an in-progress foundation, not a production-ready service. Host migrations exist but have not yet been applied to PostgreSQL in this environment. Identity client configuration, invitation email delivery, tenant-aware request authorization coverage, document workflows, and domain-specific AI operations remain to be implemented.
