from dataclasses import dataclass
import ipaddress
import os
from urllib.parse import urlparse


@dataclass(frozen=True)
class Settings:
    local_llm_base_url: str
    local_llm_model: str | None
    local_llm_timeout_seconds: float


def _validate_local_url(value: str) -> str:
    parsed = urlparse(value)
    if parsed.scheme not in {"http", "https"} or not parsed.hostname:
        raise ValueError("LOCAL_LLM_BASE_URL must be an HTTP(S) URL for a local runtime")

    host = parsed.hostname.lower()
    known_local_hosts = {"localhost", "ollama", "host.docker.internal"}
    try:
        address = ipaddress.ip_address(host)
        is_private_address = address.is_private or address.is_loopback or address.is_link_local
    except ValueError:
        is_private_address = host in known_local_hosts or host.endswith(".internal") or host.endswith(".local")

    if not is_private_address:
        raise ValueError("LOCAL_LLM_BASE_URL must point to a loopback or private local-network runtime")
    return value.rstrip("/")


def get_settings() -> Settings:
    timeout = float(os.getenv("LOCAL_LLM_TIMEOUT_SECONDS", "120"))
    if timeout <= 0 or timeout > 600:
        raise ValueError("LOCAL_LLM_TIMEOUT_SECONDS must be between 1 and 600")

    model = os.getenv("LOCAL_LLM_MODEL", "").strip() or None
    return Settings(
        local_llm_base_url=_validate_local_url(
            os.getenv("LOCAL_LLM_BASE_URL", "http://127.0.0.1:11434")
        ),
        local_llm_model=model,
        local_llm_timeout_seconds=timeout,
    )
