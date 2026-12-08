"""Drops model output that cannot be found in the resume text.

Small local models occasionally invent skills or paraphrase evidence. Values that the user will see as "taken
from your resume" must be traceable to it, so ungrounded skills are removed and ungrounded evidence is cleared.
"""

from __future__ import annotations

import re
import unicodedata

from app.resume_schemas import ParsedResume

WHITESPACE = re.compile(r"\s+")


def normalize(value: str) -> str:
    folded = unicodedata.normalize("NFKC", value).casefold()
    # Turkish dotted capital I folds to "i̇" (i + combining dot); treat it as a plain "i".
    folded = folded.replace("i̇", "i")
    return WHITESPACE.sub(" ", folded).strip()


class _Source:
    def __init__(self, text: str) -> None:
        self._text = normalize(text)

    def contains(self, value: str | None) -> bool:
        return bool(value) and normalize(value) in self._text

    def keep(self, value: str | None) -> str | None:
        return value if self.contains(value) else None


def ground_resume(resume: ParsedResume, source_text: str) -> ParsedResume:
    source = _Source(source_text)

    skills = [
        skill.model_copy(update={"evidence": source.keep(skill.evidence)})
        for skill in resume.skills
        if source.contains(skill.name)
    ]
    experiences = [
        experience.model_copy(
            update={
                "skills": [name for name in experience.skills if source.contains(name)],
                "evidence": source.keep(experience.evidence),
            }
        )
        for experience in resume.experiences
    ]
    education = [item.model_copy(update={"evidence": source.keep(item.evidence)}) for item in resume.education]
    # Language names are often translated ("English" for "İngilizce"), so only their evidence is checked.
    languages = [item.model_copy(update={"evidence": source.keep(item.evidence)}) for item in resume.languages]
    certifications = [name for name in resume.certifications if source.contains(name)]

    return resume.model_copy(
        update={
            "skills": _distinct_skills(skills),
            "experiences": experiences,
            "education": education,
            "languages": languages,
            "certifications": certifications,
        }
    )


def _distinct_skills(skills: list) -> list:
    seen: set[str] = set()
    distinct = []
    for skill in skills:
        key = normalize(skill.name)
        if key not in seen:
            seen.add(key)
            distinct.append(skill)
    return distinct
