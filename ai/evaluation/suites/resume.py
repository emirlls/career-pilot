"""Resume parsing: structured fields the parser extracts (after grounding) against hand-labelled expectations."""

from __future__ import annotations

from dataclasses import dataclass
from typing import Any

from app.config import Settings
from app.ollama_client import OllamaClient
from app.resume_grounding import normalize
from app.resume_service import ResumeService
from evaluation import prompts
from evaluation.cases import ResumeCase
from evaluation.metrics import SetCounts, compare_sets, mean, set_differences, sum_counts
from evaluation.report import Metric
from evaluation.suites.base import Suite, metric


@dataclass(frozen=True)
class ResumeScore:
    skills: SetCounts
    languages: SetCounts
    certifications: SetCounts
    experience_count_correct: bool
    education_count_correct: bool
    full_name_correct: bool | None
    missing_skills: list[str]
    unexpected_skills: list[str]


class ResumeSuite(Suite[ResumeCase, ResumeScore]):
    name = "resume"
    dataset = "resume"
    case_type = ResumeCase
    prompt = prompts.RESUME

    def __init__(self, client: OllamaClient, settings: Settings) -> None:
        super().__init__(client, settings)
        self._service = ResumeService(client, settings.max_prompt_characters)

    async def score(self, case: ResumeCase) -> ResumeScore:
        resume = await self._service.parse(case.text)
        expected = case.expected
        skills = [skill.name for skill in resume.skills]
        missing, unexpected = set_differences(skills, expected.skills)

        return ResumeScore(
            skills=compare_sets(skills, expected.skills),
            languages=compare_sets([language.name for language in resume.languages], expected.languages),
            certifications=compare_sets(resume.certifications, expected.certifications),
            experience_count_correct=len(resume.experiences) == expected.experience_count,
            education_count_correct=len(resume.education) == expected.education_count,
            full_name_correct=None
            if expected.full_name is None
            else normalize(resume.full_name or "") == normalize(expected.full_name),
            missing_skills=missing,
            unexpected_skills=unexpected,
        )

    def describe(self, score: ResumeScore) -> dict[str, Any]:
        return {
            "skillPrecision": score.skills.precision,
            "skillRecall": score.skills.recall,
            "missingSkills": score.missing_skills,
            "unexpectedSkills": score.unexpected_skills,
            "experienceCountCorrect": score.experience_count_correct,
            "educationCountCorrect": score.education_count_correct,
            "fullNameCorrect": score.full_name_correct,
        }

    def summarize(self, scores: list[ResumeScore]) -> list[Metric]:
        skills = sum_counts(score.skills for score in scores)
        return [
            metric("skillPrecision", skills.precision),
            metric("skillRecall", skills.recall),
            metric("skillF1", skills.f1),
            metric("languageRecall", sum_counts(score.languages for score in scores).recall),
            metric("certificationRecall", sum_counts(score.certifications for score in scores).recall),
            metric("experienceCountAccuracy", mean(float(score.experience_count_correct) for score in scores)),
            metric("educationCountAccuracy", mean(float(score.education_count_correct) for score in scores)),
            metric(
                "fullNameAccuracy",
                mean(None if score.full_name_correct is None else float(score.full_name_correct) for score in scores),
            ),
        ]
