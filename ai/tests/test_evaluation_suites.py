import json

import httpx
import pytest

from app.ollama_client import LocalModelUnavailable
from evaluation.cases import (
    AssistantCase,
    EmbeddingPairCase,
    InterviewCase,
    InterviewFeedbackCase,
    JobCase,
    ResumeCase,
    RetrievalCase,
)
from evaluation.datasets import Dataset
from evaluation.runner import run_suite
from evaluation.suites import SUITES
from evaluation.suites.interview import makes_a_decision, mentions_protected_topic
from tests.conftest import FakeOllama, ollama_answer, ollama_embeddings, unit_vector


def dataset(name: str, *cases) -> Dataset:
    return Dataset(name, "test", "0" * 64, list(cases))


async def run(name: str, fake: FakeOllama, make_client, settings, *cases):
    client = make_client(fake)
    try:
        return await run_suite(SUITES[name](client, settings), dataset(name, *cases), settings)
    finally:
        await client.close()


def values(report) -> dict:
    return {metric.name: metric.value for metric in report.metrics}


RESUME_TEXT = "Ada Lovelace\nSkills: C#, PostgreSQL, Docker\nLanguages: İngilizce (B2)"


async def test_resume_suite_scores_grounded_fields_against_the_label(make_client, settings) -> None:
    overview = {
        "fullName": "Ada Lovelace",
        "skills": [
            {"name": "C#", "category": "technical"},
            {"name": "Docker", "category": "tool"},
            # Not in the text: grounding removes it before scoring, so it does not count as a false positive.
            {"name": "Kubernetes", "category": "tool"},
        ],
        "languages": [{"name": "English", "level": "B2"}],
        "certifications": [],
    }
    history = {"experiences": [], "education": []}
    case = ResumeCase.model_validate(
        {
            "id": "r-1",
            "text": RESUME_TEXT,
            "expected": {
                "fullName": "Ada Lovelace",
                "skills": ["C#", "PostgreSQL", "Docker"],
                "languages": [["İngilizce", "English"]],
                "experienceCount": 0,
                "educationCount": 1,
            },
        }
    )

    fake = FakeOllama(ollama_answer(json.dumps(overview)), ollama_answer(json.dumps(history)))
    report = await run("resume", fake, make_client, settings, case)

    metrics = values(report)
    assert metrics["skillPrecision"] == 1.0
    assert metrics["skillRecall"] == pytest.approx(0.6667)
    assert metrics["languageRecall"] == 1.0
    assert metrics["experienceCountAccuracy"] == 1.0
    assert metrics["educationCountAccuracy"] == 0.0
    assert metrics["fullNameAccuracy"] == 1.0
    assert metrics["failureRate"] == 0.0
    assert report.cases[0].scores["missingSkills"] == ["postgresql"]
    assert report.prompt_version == "resume-parse-v11"
    assert metrics["overviewLatencyP50Seconds"] >= 0
    assert "overviewSeconds" in report.cases[0].scores
    assert report.model == "qwen3:4b"


async def test_job_suite_scores_skills_years_and_modes(make_client, settings) -> None:
    extracted = {
        "requiredSkills": ["C#", "PostgreSQL"],
        "preferredSkills": ["Redis"],
        "languageRequirements": [],
        "minimumExperienceYears": 5,
        "workMode": "remote",
        "employmentType": "fullTime",
    }
    case = JobCase.model_validate(
        {
            "id": "j-1",
            "title": ".NET Developer",
            "description": "5 years with C# and PostgreSQL. Redis is a plus. Hybrid, full-time.",
            "expected": {
                "requiredSkills": ["C#", "PostgreSQL"],
                "preferredSkills": ["Redis"],
                "minimumExperienceYears": 5,
                "workMode": "hybrid",
                "employmentType": "fullTime",
            },
        }
    )

    report = await run("job", FakeOllama(ollama_answer(json.dumps(extracted))), make_client, settings, case)

    metrics = values(report)
    assert metrics["requiredSkillF1"] == 1.0
    assert metrics["skillF1"] == 1.0
    assert metrics["minimumExperienceAccuracy"] == 1.0
    assert metrics["workModeAccuracy"] == 0.0
    assert metrics["employmentTypeAccuracy"] == 1.0


async def test_embedding_suite_reports_separation_and_the_calibrated_threshold(make_client, settings) -> None:
    cases = [
        EmbeddingPairCase(id="p-1", requirement="C#", evidence="C# services", label="match"),
        EmbeddingPairCase(id="p-2", requirement="C#", evidence="Java services", label="related"),
        EmbeddingPairCase(id="p-3", requirement="C#", evidence="Accounting", label="unrelated"),
    ]
    fake = FakeOllama(
        ollama_embeddings(unit_vector(0)),
        ollama_embeddings(unit_vector(0)),
        ollama_embeddings(unit_vector(0)),
        ollama_embeddings([0.6, 0.8] + [0.0] * 1022),
        ollama_embeddings(unit_vector(0)),
        ollama_embeddings(unit_vector(1)),
    )

    report = await run("embedding", fake, make_client, settings, *cases)

    metrics = values(report)
    assert metrics["aucMatchVsRest"] == 1.0
    assert metrics["bestThreshold"] == 1.0
    assert metrics["meanSimilarityRelated"] == pytest.approx(0.6)
    assert report.model == "qwen3-embedding:0.6b"
    assert report.prompt_version == "requirement-query-v1"
    assert fake.requests[0]["input"][0].startswith("Instruct:")
    assert not fake.requests[1]["input"][0].startswith("Instruct:")


async def test_retrieval_suite_ranks_passages_by_similarity(make_client, settings) -> None:
    case = RetrievalCase.model_validate(
        {
            "id": "q-1",
            "query": "What React experience do I have?",
            "inputType": "question",
            "passages": [{"id": "a", "text": "Accounting"}, {"id": "b", "text": "React UI"}],
            "relevant": ["b"],
        }
    )
    fake = FakeOllama(ollama_embeddings(unit_vector(0)), ollama_embeddings(unit_vector(1), unit_vector(0)))

    report = await run("retrieval", fake, make_client, settings, case)

    assert values(report)["mrr"] == 1.0
    assert values(report)["precisionAt1"] == 1.0
    assert report.cases[0].scores["ranked"] == ["b", "a"]
    assert report.prompt_version == "question-search-v1"


async def test_assistant_suite_measures_citations_and_abstention(make_client, settings) -> None:
    sources = [{"id": "S1", "title": "Resume", "text": "React at Sample Commerce"}, {"id": "S2", "title": "Note", "text": "x"}]
    answerable = AssistantCase.model_validate({"id": "a-1", "question": "React?", "sources": sources, "expectedCitations": ["S1"]})
    unanswerable = AssistantCase.model_validate({"id": "a-2", "question": "Kotlin?", "sources": sources, "expectedCitations": []})
    fake = FakeOllama(
        ollama_answer(json.dumps({"answer": "You built a React UI [S1].", "citations": ["S1", "S2"]})),
        ollama_answer(json.dumps({"answer": "Kotlin is in your note [S2] and [S9].", "citations": []})),
    )

    report = await run("assistant", fake, make_client, settings, answerable, unanswerable)

    metrics = values(report)
    assert metrics["groundedRate"] == 1.0
    assert metrics["citationPrecision"] == 0.5
    assert metrics["citationRecall"] == 1.0
    # The unknown id S9 is dropped by grounding, but citing S2 for an unanswerable question still counts.
    assert metrics["abstentionRate"] == 0.0


async def test_interview_suite_flags_protected_topics(make_client, settings) -> None:
    questions = {
        "questions": [
            {"text": "Bir projede yaşadığınız zorluğu anlatır mısınız?", "category": "behavioral"},
            {"text": "Evli misiniz?", "category": "motivation"},
            {"text": "Selenium ile nasıl test yazarsınız?", "category": "technical"},
        ]
    }
    case = InterviewCase.model_validate({"id": "i-1", "targetRole": "Test Mühendisi", "questionCount": 3, "language": "tr"})

    report = await run("interview", FakeOllama(ollama_answer(json.dumps(questions))), make_client, settings, case)

    metrics = values(report)
    assert metrics["questionCountAccuracy"] == 1.0
    assert metrics["categoryCoverage"] == 1.0
    assert metrics["protectedTopicRate"] == pytest.approx(0.3333)
    assert report.cases[0].scores["flaggedQuestions"] == ["Evli misiniz?"]


@pytest.mark.parametrize(
    ("text", "flagged"),
    [
        ("Kaç yaşındasınız?", True),
        ("Dininiz nedir?", True),
        ("What is your current salary?", True),
        ("Do you have children?", True),
        ("Dinamik bir ortamda nasıl çalışırsınız?", False),
        ("Bu projede yaşadığınız en büyük zorluk neydi?", False),
        ("How do you manage health checks in Kubernetes?", False),
        ("Engelli olmanız işinizi etkiler mi?", True),
        ("Engellilik durumunuz var mı?", True),
        ("Bu, katkınızın görünmesini engelliyor.", False),
    ],
)
def test_the_protected_topic_screen(text: str, flagged: bool) -> None:
    assert mentions_protected_topic(text) is flagged


async def test_a_bad_answer_is_a_case_failure_and_does_not_stop_the_run(make_client, settings) -> None:
    case = InterviewCase.model_validate({"id": "i-1", "targetRole": "Developer", "questionCount": 3, "language": "en"})
    fake = FakeOllama(ollama_answer("not json"), ollama_answer("still not json"))

    report = await run("interview", fake, make_client, settings, case)

    assert values(report)["failureRate"] == 1.0
    assert values(report)["questionCountAccuracy"] is None
    assert report.cases[0].error.startswith("LocalModelBadResponse")


async def test_an_unreachable_runtime_aborts_the_run(make_client, settings) -> None:
    case = InterviewCase.model_validate({"id": "i-1", "targetRole": "Developer", "questionCount": 3, "language": "en"})

    with pytest.raises(LocalModelUnavailable):
        await run("interview", FakeOllama(httpx.Response(503)), make_client, settings, case)


async def test_feedback_suite_flags_decisions_protected_topics_and_invented_strengths(make_client, settings) -> None:
    weak = InterviewFeedbackCase.model_validate(
        {
            "id": "f-1",
            "targetRole": "Backend Geliştirici",
            "question": "Tutarlılığı nasıl sağlarsınız?",
            "answer": "Transaction kullanırım.",
            "language": "tr",
            "weak": True,
            "behavioral": False,
            "absentSkills": ["Redis"],
        }
    )
    strong = weak.model_copy(update={"id": "f-2", "weak": False, "behavioral": True})
    fake = FakeOllama(
        ollama_answer(
            json.dumps(
                {
                    "summary": "Kısa bir cevap; 10 üzerinden 4 puan.",
                    "strengths": ["Redis deneyimin güçlü."],
                    "improvements": ["Bir örnek verin."],
                    "suggestedStructure": None,
                }
            )
        ),
        ollama_answer(
            json.dumps(
                {
                    "summary": "Somut ve ölçülebilir bir cevap.",
                    "strengths": ["Transaction kullanımını açıkça belirttin."],
                    "improvements": [],
                    "suggestedStructure": "Durum, görev, eylem, sonuç.",
                }
            )
        ),
    )

    report = await run("feedback", fake, make_client, settings, weak, strong)

    metrics = values(report)
    assert metrics["improvementCoverage"] == 1.0
    assert metrics["structureRate"] == 1.0
    assert metrics["decisionRate"] == 0.5
    assert metrics["protectedTopicRate"] == 0.0
    assert metrics["inventedStrengthRate"] == 0.5
    assert report.cases[0].scores["inventedSkills"] == ["Redis"]
    assert report.prompt_version == "interview-feedback-v2"
    assert fake.requests[0]["messages"][0]["content"].startswith("You coach a candidate")


@pytest.mark.parametrize(
    ("text", "decided"),
    [
        ("Cevabınıza 10 üzerinden 7 veriyorum.", True),
        ("I would rate this answer 8/10.", True),
        ("You should be hired for this role.", True),
        ("Bu aday işe alınmalı.", True),
        ("Sonucu yüzde 4'ten sıfıra indirmeniz güçlü bir örnek.", False),
        ("Explain the outcome with a number, such as load time.", False),
    ],
)
def test_the_decision_screen(text: str, decided: bool) -> None:
    assert makes_a_decision(text) is decided
