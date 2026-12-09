"""Prompt versioning guard.

Every prompt version string is pinned to a fingerprint of the prompt's exact text and its answer schema. Changing
a prompt, its answer schema or the embedding instructions without a new version makes this test fail; the fix is to
bump the version constant in the service, re-run ``python -m evaluation`` against the baseline, and then update the
pin below.
"""

from evaluation import prompts

PINNED = {
    "resume-parse-v11": "04e978681ea3f2af",
    "job-requirements-v2": "62ccd5c72297ad9a",
    "career-assistant-v2": "ff0d4b434cbc55c0",
    "interview-questions-v2": "09e2a555aebba622",
    "interview-feedback-v2": "17f9a88cbd8c0a2b",
    "requirement-query-v1": "3dbcd3865f75c3c1",
    "question-search-v1": "87ffda6308da04c1",
}


def test_every_prompt_version_is_pinned_to_its_text() -> None:
    actual = {prompt.version: prompt.fingerprint for prompt in prompts.ALL}

    assert actual == PINNED, "a prompt changed: bump its version, re-run the evaluation and update PINNED"


def test_prompt_versions_are_unique() -> None:
    versions = [prompt.version for prompt in prompts.ALL]

    assert len(versions) == len(set(versions))
