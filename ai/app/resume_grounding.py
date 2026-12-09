"""Turns the model's answers into a resume the user can trust: every value shown as "taken from your resume" is found
in the resume text.

Small local models occasionally invent skills or paraphrase. Skills and certifications that are not in the text are
removed. Evidence is never written by the model: it is the passage of the text that names the skill, job, school or
language, quoted word for word, so it is always a real quote and costs the model nothing to produce.
"""

from __future__ import annotations

import re
import unicodedata

from app.resume_answers import ResumeHistoryAnswer, ResumeOverviewAnswer
from app.resume_schemas import (
    EVIDENCE_MAX_LENGTH,
    EXPERIENCE_EVIDENCE_MAX_LENGTH,
    NAME_MAX_LENGTH,
    ParsedResume,
    ResumeEducation,
    ResumeExperience,
    ResumeLanguage,
    ResumeSkill,
)

WHITESPACE = re.compile(r"\s+")
WORD = re.compile(r"\S+")
SEGMENT_END = re.compile(r"(?<=[.;!?•|])\s+")
# A skill named once in the resume is likelier a passing mention than one named in several places.
SINGLE_MENTION_CONFIDENCE = 0.8
REPEATED_MENTION_CONFIDENCE = 0.95


def normalize(value: str) -> str:
    folded = unicodedata.normalize("NFKC", value).casefold()
    # Turkish dotted capital I folds to "i̇" (i + combining dot); treat it as a plain "i".
    folded = folded.replace("i̇", "i")
    return WHITESPACE.sub(" ", folded).strip()


class ResumeText:
    """The resume text, searched the way its values are compared: ignoring case, accents of "İ" and spacing."""

    def __init__(self, text: str) -> None:
        self._lines = [line.strip() for line in text.splitlines() if line.strip()]
        self._normalized = normalize(text)

    def contains(self, value: str | None) -> bool:
        return bool(value) and normalize(value) in self._normalized

    def mentions(self, value: str) -> int:
        return self._normalized.count(normalize(value))

    def quote(self, value: str | None, limit: int) -> str | None:
        """The shortest passage around the first line naming ``value``, at most ``limit`` characters, verbatim."""
        if not value:
            return None
        key = normalize(value)
        for line in self._lines:
            if key in normalize(line):
                return _passage(line, key, limit)
        return None


def _passage(line: str, key: str, limit: int) -> str:
    if len(line) <= limit:
        return line
    segment = next((part for part in SEGMENT_END.split(line) if key in normalize(part)), line).strip()
    if len(segment) <= limit:
        return segment
    # Still too long: the words around the first one naming the value, cut at word ends.
    words = list(WORD.finditer(segment))
    key_start = key.split(" ")[0]
    first_word = next((index for index, word in enumerate(words) if key_start in normalize(word.group())), 0)
    start = max(first_word - 3, 0)
    end = start
    while end < len(words) and words[end].end() - words[start].start() <= limit:
        end += 1
    end = max(end, start + 1)
    return segment[words[start].start() : words[end - 1].end()][:limit]


def build_overview(answer: ResumeOverviewAnswer, text: str) -> ParsedResume:
    source = ResumeText(text)
    languages = [
        ResumeLanguage(
            name=language.name, level=language.level, evidence=source.quote(language.name, EVIDENCE_MAX_LENGTH)
        )
        for language in answer.languages
    ]
    skills = [
        ResumeSkill(
            name=skill.name,
            category=skill.category,
            evidence=source.quote(skill.name, EVIDENCE_MAX_LENGTH),
            confidence=REPEATED_MENTION_CONFIDENCE if source.mentions(skill.name) > 1 else SINGLE_MENTION_CONFIDENCE,
        )
        for skill in _distinct(answer.skills, key=lambda skill: skill.name)
        if source.contains(skill.name)
    ]
    return ParsedResume(
        full_name=answer.full_name,
        headline=answer.headline,
        summary=answer.summary,
        location=answer.location,
        skills=skills,
        languages=languages,
        certifications=[name for name in answer.certifications if source.contains(name)],
    )


def build_history(answer: ResumeHistoryAnswer, text: str) -> ParsedResume:
    source = ResumeText(text)
    experiences = [
        ResumeExperience(
            company=item.company,
            title=item.title,
            start_date=item.start_date,
            end_date=item.end_date,
            is_current=item.is_current,
            description=item.description,
            skills=_distinct([name for name in item.skills if source.contains(name)], key=lambda name: name),
            evidence=source.quote(item.company, EXPERIENCE_EVIDENCE_MAX_LENGTH)
            or source.quote(item.title, EXPERIENCE_EVIDENCE_MAX_LENGTH),
        )
        for item in answer.experiences
    ]
    education = [
        ResumeEducation(
            institution=item.institution,
            degree=item.degree,
            field=item.field,
            start_date=item.start_date,
            end_date=item.end_date,
            evidence=source.quote(item.institution, EVIDENCE_MAX_LENGTH)
            or source.quote(item.field, EVIDENCE_MAX_LENGTH),
        )
        for item in answer.education
    ]
    return ParsedResume(experiences=experiences, education=education)


def combine(overview: ParsedResume, history: ParsedResume) -> ParsedResume:
    history_fields = history.model_dump(include={"experiences", "education"})
    return ParsedResume.model_validate(overview.model_dump() | history_fields)


def _distinct(items: list, key) -> list:
    seen: set[str] = set()
    distinct = []
    for item in items:
        name = normalize(key(item))
        if name and len(key(item)) <= NAME_MAX_LENGTH and name not in seen:
            seen.add(name)
            distinct.append(item)
    return distinct
