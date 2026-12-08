import json
from pathlib import Path

import pytest

from evaluation.cases import AssistantCase, EmbeddingPairCase, ResumeCase, RetrievalCase
from evaluation.datasets import DatasetError, load_dataset, load_manifest
from evaluation.suites import SUITES


def write_manifest(directory: Path, **overrides) -> None:
    entry = {
        "file": "resume_cases.jsonl",
        "version": "1",
        "description": "test",
        "labelledBy": "manual",
        "synthetic": True,
        "containsPersonalData": False,
        **overrides,
    }
    (directory / "manifest.json").write_text(json.dumps({"datasets": {"resume": entry}}), encoding="utf-8")


RESUME_LINE = json.dumps({"id": "r-1", "text": "Ada", "expected": {"experienceCount": 0, "educationCount": 0}})


def test_every_shipped_dataset_loads_with_its_suite() -> None:
    manifest = load_manifest()

    for suite in SUITES.values():
        dataset = load_dataset(suite.dataset, suite.case_type)
        assert dataset.cases
        assert len(dataset.sha256) == 64
        assert manifest.datasets[suite.dataset].synthetic is True


def test_the_embedding_pairs_stay_balanced() -> None:
    cases = load_dataset("embedding", EmbeddingPairCase).cases

    counts = {label: sum(1 for case in cases if case.label == label) for label in ("match", "related", "unrelated")}
    assert counts == {"match": 14, "related": 14, "unrelated": 14}


def test_the_assistant_set_has_answerable_and_unanswerable_cases() -> None:
    cases = load_dataset("assistant", AssistantCase).cases

    assert any(case.answerable for case in cases)
    assert any(not case.answerable for case in cases)


@pytest.mark.parametrize("overrides", [{"synthetic": False}, {"containsPersonalData": True}, {"file": "../cv.jsonl"}])
def test_a_dataset_that_is_not_declared_synthetic_and_personal_data_free_is_refused(tmp_path: Path, overrides: dict) -> None:
    write_manifest(tmp_path, **overrides)
    (tmp_path / "resume_cases.jsonl").write_text(RESUME_LINE, encoding="utf-8")

    with pytest.raises(DatasetError):
        load_dataset("resume", ResumeCase, tmp_path)


def test_invalid_lines_and_repeated_ids_are_refused(tmp_path: Path) -> None:
    write_manifest(tmp_path)
    path = tmp_path / "resume_cases.jsonl"

    path.write_text(RESUME_LINE + "\n" + RESUME_LINE, encoding="utf-8")
    with pytest.raises(DatasetError, match="repeats case ids: r-1"):
        load_dataset("resume", ResumeCase, tmp_path)

    path.write_text(RESUME_LINE + "\n" + json.dumps({"id": "r-2", "text": "Ada"}), encoding="utf-8")
    with pytest.raises(DatasetError, match="line 2"):
        load_dataset("resume", ResumeCase, tmp_path)


def test_unknown_datasets_and_missing_files_are_refused(tmp_path: Path) -> None:
    write_manifest(tmp_path)

    with pytest.raises(DatasetError, match="no dataset named"):
        load_dataset("job", ResumeCase, tmp_path)
    with pytest.raises(DatasetError, match="not found"):
        load_dataset("resume", ResumeCase, tmp_path)


def test_relevant_passages_and_expected_citations_must_exist() -> None:
    passages = [{"id": "a", "text": "x"}, {"id": "b", "text": "y"}]

    with pytest.raises(ValueError):
        RetrievalCase.model_validate({"id": "q", "query": "q", "inputType": "question", "passages": passages, "relevant": ["c"]})
    with pytest.raises(ValueError):
        AssistantCase.model_validate({"id": "q", "question": "q", "sources": [], "expectedCitations": ["S1"]})


def test_the_dataset_identity_does_not_depend_on_line_endings(tmp_path: Path) -> None:
    write_manifest(tmp_path)
    path = tmp_path / "resume_cases.jsonl"
    second = RESUME_LINE.replace("r-1", "r-2")

    path.write_bytes(f"{RESUME_LINE}\n{second}\n".encode())
    unix = load_dataset("resume", ResumeCase, tmp_path).sha256
    path.write_bytes(f"{RESUME_LINE}\r\n{second}\r\n".encode())

    assert load_dataset("resume", ResumeCase, tmp_path).sha256 == unix
