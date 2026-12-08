"""Job requirement extraction: skills, minimum experience, work mode and employment type of a posting."""

from __future__ import annotations

from dataclasses import dataclass
from typing import Any

from app.config import Settings
from app.job_schemas import JobRequirementsRequest
from app.job_service import JobRequirementsService
from app.ollama_client import OllamaClient
from evaluation import prompts
from evaluation.cases import JobCase
from evaluation.metrics import SetCounts, compare_sets, mean, set_differences, sum_counts
from evaluation.report import Metric
from evaluation.suites.base import Suite, metric


@dataclass(frozen=True)
class JobScore:
    required_skills: SetCounts
    all_skills: SetCounts
    minimum_experience_correct: bool
    work_mode_correct: bool
    employment_type_correct: bool
    missing_skills: list[str]
    unexpected_skills: list[str]


class JobRequirementsSuite(Suite[JobCase, JobScore]):
    name = "job"
    dataset = "job"
    case_type = JobCase
    prompt = prompts.JOB_REQUIREMENTS

    def __init__(self, client: OllamaClient, settings: Settings) -> None:
        super().__init__(client, settings)
        self._service = JobRequirementsService(client, settings.max_prompt_characters)

    async def score(self, case: JobCase) -> JobScore:
        requirements = await self._service.extract(JobRequirementsRequest(title=case.title, description=case.description))
        expected = case.expected
        # Required and preferred are judged together for coverage, and separately for the required list, because
        # the split is the harder (and more subjective) part of the task.
        predicted_all = [*requirements.required_skills, *requirements.preferred_skills]
        expected_all = [*expected.required_skills, *expected.preferred_skills]
        missing, unexpected = set_differences(predicted_all, expected_all)

        return JobScore(
            required_skills=compare_sets(requirements.required_skills, expected.required_skills),
            all_skills=compare_sets(predicted_all, expected_all),
            minimum_experience_correct=requirements.minimum_experience_years == expected.minimum_experience_years,
            work_mode_correct=requirements.work_mode == expected.work_mode,
            employment_type_correct=requirements.employment_type == expected.employment_type,
            missing_skills=missing,
            unexpected_skills=unexpected,
        )

    def describe(self, score: JobScore) -> dict[str, Any]:
        return {
            "requiredSkillPrecision": score.required_skills.precision,
            "requiredSkillRecall": score.required_skills.recall,
            "missingSkills": score.missing_skills,
            "unexpectedSkills": score.unexpected_skills,
            "minimumExperienceCorrect": score.minimum_experience_correct,
            "workModeCorrect": score.work_mode_correct,
            "employmentTypeCorrect": score.employment_type_correct,
        }

    def summarize(self, scores: list[JobScore]) -> list[Metric]:
        required = sum_counts(score.required_skills for score in scores)
        return [
            metric("requiredSkillPrecision", required.precision),
            metric("requiredSkillRecall", required.recall),
            metric("requiredSkillF1", required.f1),
            metric("skillF1", sum_counts(score.all_skills for score in scores).f1),
            metric("minimumExperienceAccuracy", mean(float(score.minimum_experience_correct) for score in scores)),
            metric("workModeAccuracy", mean(float(score.work_mode_correct) for score in scores)),
            metric("employmentTypeAccuracy", mean(float(score.employment_type_correct) for score in scores)),
        ]
