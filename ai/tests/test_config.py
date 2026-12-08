import pytest

from app.config import SettingsError, load_settings, validate_local_url


@pytest.mark.parametrize("url", ["http://ollama:11434", "http://127.0.0.1:11434", "http://10.1.2.3", "http://gpu.internal"])
def test_local_runtime_addresses_are_accepted(url: str) -> None:
    assert validate_local_url(url + "/") == url


@pytest.mark.parametrize("url", ["https://api.openai.com", "http://8.8.8.8", "ollama:11434", "file:///etc/passwd"])
def test_remote_or_malformed_addresses_are_refused(url: str) -> None:
    with pytest.raises(SettingsError):
        validate_local_url(url)


def test_defaults_fit_a_cpu_only_server(monkeypatch: pytest.MonkeyPatch) -> None:
    for name in ["LOCAL_LLM_MODEL", "LOCAL_LLM_THINK", "LOCAL_LLM_MAX_CONCURRENCY", "LOCAL_LLM_BASE_URL", "LOCAL_EMBEDDING_MODEL"]:
        monkeypatch.delenv(name, raising=False)

    settings = load_settings()

    assert settings.model == "qwen3:4b-instruct-2507-q4_K_M"
    assert settings.think is None
    assert settings.max_concurrency == 1
    assert settings.embedding_model == "qwen3-embedding:0.6b"
    assert settings.embedding_num_ctx == 2048
    assert settings.num_thread is None


def test_the_thread_count_is_read_when_set(monkeypatch: pytest.MonkeyPatch) -> None:
    monkeypatch.setenv("LOCAL_LLM_NUM_THREAD", "4")

    assert load_settings().num_thread == 4


@pytest.mark.parametrize(
    ("name", "value"),
    [
        ("LOCAL_LLM_TIMEOUT_SECONDS", "0"),
        ("LOCAL_LLM_THINK", "maybe"),
        ("LOCAL_LLM_NUM_CTX", "abc"),
        ("LOCAL_EMBEDDING_NUM_CTX", "100"),
        ("LOCAL_LLM_NUM_THREAD", "0"),
        ("LOCAL_LLM_NUM_THREAD", "2.5"),
    ],
)
def test_invalid_settings_fail_at_startup(monkeypatch: pytest.MonkeyPatch, name: str, value: str) -> None:
    monkeypatch.setenv(name, value)

    with pytest.raises(SettingsError):
        load_settings()
