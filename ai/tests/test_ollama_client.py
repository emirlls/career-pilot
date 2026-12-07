import httpx
import pytest

from app.ollama_client import LocalModelBadResponse, LocalModelTimeout, LocalModelUnavailable, strip_thinking
from tests.conftest import FakeOllama, ollama_answer


async def test_a_chat_sends_the_cpu_friendly_options(make_client) -> None:
    fake = FakeOllama(ollama_answer("Merhaba"))
    client = make_client(fake)

    answer = await client.chat([{"role": "user", "content": "Selam"}], temperature=0.3)

    assert answer == "Merhaba"
    request = fake.requests[0]
    assert "think" not in request
    assert request["stream"] is False
    assert request["keep_alive"] == "30m"
    assert request["options"] == {"temperature": 0.3, "num_ctx": 8192, "num_predict": 3072}
    assert "format" not in request


async def test_thinking_is_turned_off_for_hybrid_models(settings) -> None:
    from dataclasses import replace

    import httpx

    from app.ollama_client import OllamaClient

    fake = FakeOllama(ollama_answer("Cevap"))
    client = OllamaClient(replace(settings, think=False), transport=httpx.MockTransport(fake))

    await client.chat([{"role": "user", "content": "x"}], temperature=0)

    assert fake.requests[0]["think"] is False


async def test_reasoning_blocks_are_removed(make_client) -> None:
    client = make_client(FakeOllama(ollama_answer("<think>\nhmm\n</think>\n\nCevap")))

    assert await client.chat([{"role": "user", "content": "x"}], temperature=0) == "Cevap"


def test_an_unterminated_reasoning_block_leaves_nothing() -> None:
    assert strip_thinking("<think>uzun bir düşünce") == ""


@pytest.mark.parametrize(
    ("response", "error"),
    [
        (httpx.Response(404, json={"error": "model not found"}), LocalModelUnavailable),
        (httpx.Response(500), LocalModelUnavailable),
        (httpx.Response(400), LocalModelBadResponse),
        (httpx.Response(200, text="not json"), LocalModelBadResponse),
        (httpx.Response(200, json={"message": {}}), LocalModelBadResponse),
        (ollama_answer("<think>only thinking</think>"), LocalModelBadResponse),
    ],
)
async def test_runtime_failures_map_to_retryable_or_final_errors(make_client, response, error) -> None:
    client = make_client(FakeOllama(response))

    with pytest.raises(error):
        await client.chat([{"role": "user", "content": "x"}], temperature=0)


async def test_network_failures_are_unavailable_or_timeout(make_client) -> None:
    def refuse(request: httpx.Request) -> httpx.Response:
        raise httpx.ConnectError("refused", request=request)

    def stall(request: httpx.Request) -> httpx.Response:
        raise httpx.ReadTimeout("slow", request=request)

    with pytest.raises(LocalModelUnavailable):
        await make_client(FakeOllama(refuse)).chat([{"role": "user", "content": "x"}], temperature=0)
    with pytest.raises(LocalModelTimeout):
        await make_client(FakeOllama(stall)).chat([{"role": "user", "content": "x"}], temperature=0)


async def test_readiness_requires_the_configured_model(make_client) -> None:
    assert await make_client(FakeOllama()).is_model_available() is True
