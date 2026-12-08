import json

import pytest

from app.answer_schema import answer_schema
from app.interview_schemas import InterviewFeedback, InterviewFeedbackRequest, InterviewQuestion, InterviewQuestionsRequest
from app.interview_service import InterviewService, distinct_questions
from app.ollama_client import LocalModelBadResponse
from tests.conftest import FakeOllama, ollama_answer


def test_repeated_questions_are_removed_and_the_count_is_kept() -> None:
    questions = [
        InterviewQuestion(text="Neden bu rol?", category="motivation"),
        InterviewQuestion(text="  NEDEN bu rol? ", category="motivation"),
        InterviewQuestion(text="Docker ile ne yaptınız?", category="technical"),
        InterviewQuestion(text="Bir çatışmayı anlatın.", category="behavioral"),
    ]

    distinct = distinct_questions(questions, 2)

    assert [q.text for q in distinct] == ["Neden bu rol?", "Docker ile ne yaptınız?"]


def test_no_questions_is_a_bad_response() -> None:
    with pytest.raises(LocalModelBadResponse):
        distinct_questions([], 3)


async def test_questions_are_requested_in_the_chosen_language_without_protected_topics(make_client) -> None:
    answer = {"questions": [{"text": f"Soru {i}", "category": "technical"} for i in range(6)]}
    fake = FakeOllama(ollama_answer(json.dumps(answer)))
    service = InterviewService(make_client(fake), 12_000)

    questions = await service.questions(
        InterviewQuestionsRequest(target_role="Backend Developer", requirements=["C#"], question_count=4, language="en")
    )

    assert len(questions) == 4
    system = fake.requests[0]["messages"][0]["content"]
    assert "exactly 4" in system and "English" in system
    assert "protected" in system
    assert '"requirements": ["C#"]' in fake.requests[0]["messages"][1]["content"]


async def test_feedback_is_read_from_the_schema(make_client) -> None:
    answer = {"summary": "İyi", "strengths": ["Net"], "improvements": ["Sonuç ekleyin"], "suggestedStructure": "STAR"}
    fake = FakeOllama(ollama_answer(json.dumps(answer)))
    service = InterviewService(make_client(fake), 12_000)

    feedback = await service.feedback(
        InterviewFeedbackRequest(target_role="Dev", question="Bir başarı?", answer="API'yi %40 hızlandırdım.")
    )

    assert feedback.suggested_structure == "STAR"
    assert "Turkish" in fake.requests[0]["messages"][0]["content"]
    assert fake.requests[0]["format"] == answer_schema(InterviewFeedback)
