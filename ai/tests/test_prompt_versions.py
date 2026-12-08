"""Prompt versioning guard.

Every prompt version string is pinned to a fingerprint of the prompt's exact text. Changing a prompt (or the
embedding instructions) without a new version makes this test fail; the fix is to bump the version constant in the
service, re-run ``python -m evaluation`` against the baseline, and then update the pin below.
"""

from evaluation import prompts

PINNED = {
    "resume-parse-v2": "20476720c0f8965d",
    "job-requirements-v1": "0c97ee87c0cbeec1",
    "career-assistant-v1": "316697f6efdedec3",
    "interview-questions-v1": "e0834b0112da5b8c",
    "interview-feedback-v1": "e75da43f665e464e",
    "requirement-query-v1": "3dbcd3865f75c3c1",
    "question-search-v1": "87ffda6308da04c1",
}


def test_every_prompt_version_is_pinned_to_its_text() -> None:
    actual = {prompt.version: prompt.fingerprint for prompt in prompts.ALL}

    assert actual == PINNED, "a prompt changed: bump its version, re-run the evaluation and update PINNED"


def test_prompt_versions_are_unique() -> None:
    versions = [prompt.version for prompt in prompts.ALL]

    assert len(versions) == len(set(versions))
