from __future__ import annotations

from io import BytesIO
import re
from zipfile import BadZipFile, ZipFile
from xml.etree import ElementTree

from pypdf import PdfReader


MAX_RESUME_BYTES = 10 * 1024 * 1024
SUPPORTED_EXTENSIONS = frozenset({"pdf", "docx"})
MAX_PAGES = 100
MAX_EXTRACTED_CHARACTERS = 24_000
MAX_DOCX_ENTRIES = 1_000
MAX_DOCX_UNCOMPRESSED_BYTES = 20 * 1024 * 1024
MAX_DOCX_XML_BYTES = 10 * 1024 * 1024
MAX_COMPRESSION_RATIO = 100
WORD_NAMESPACE = "{http://schemas.openxmlformats.org/wordprocessingml/2006/main}"


class ResumeExtractionError(ValueError):
    """Raised when a supported resume cannot be safely extracted."""


def extract_resume_text(file_name: str, content: bytes) -> str:
    extension = file_name.rpartition(".")[2].lower()
    if extension == "pdf" and content.startswith(b"%PDF"):
        extracted_text = _extract_pdf_text(content)
    elif extension == "docx" and content.startswith(b"PK\x03\x04"):
        extracted_text = _extract_docx_text(content)
    else:
        raise ResumeExtractionError("unsupported_document")

    normalized_lines = [
        re.sub(r"[\t \f\v]+", " ", line).strip()
        for line in extracted_text.splitlines()
    ]
    normalized_text = "\n".join(line for line in normalized_lines if line)
    if not normalized_text:
        raise ResumeExtractionError("no_extractable_text")
    return normalized_text[:MAX_EXTRACTED_CHARACTERS]


def _extract_pdf_text(content: bytes) -> str:
    try:
        reader = PdfReader(BytesIO(content), strict=True)
        if reader.is_encrypted:
            raise ResumeExtractionError("encrypted_document")
        if len(reader.pages) > MAX_PAGES:
            raise ResumeExtractionError("document_too_large")
        text_parts: list[str] = []
        character_count = 0
        for page in reader.pages:
            page_text = page.extract_text() or ""
            text_parts.append(page_text[:MAX_EXTRACTED_CHARACTERS - character_count])
            character_count += len(page_text)
            if character_count >= MAX_EXTRACTED_CHARACTERS:
                break
        return "\n".join(text_parts)
    except ResumeExtractionError:
        raise
    except Exception as exception:
        raise ResumeExtractionError("invalid_document") from exception


def _extract_docx_text(content: bytes) -> str:
    try:
        with ZipFile(BytesIO(content)) as archive:
            entries = archive.infolist()
            if len(entries) > MAX_DOCX_ENTRIES:
                raise ResumeExtractionError("document_too_large")
            if sum(entry.file_size for entry in entries) > MAX_DOCX_UNCOMPRESSED_BYTES:
                raise ResumeExtractionError("document_too_large")
            if any(
                entry.file_size > 0
                and (entry.compress_size == 0 or entry.file_size / entry.compress_size > MAX_COMPRESSION_RATIO)
                for entry in entries
            ):
                raise ResumeExtractionError("invalid_document")
            if "[Content_Types].xml" not in archive.namelist():
                raise ResumeExtractionError("invalid_document")

            document_info = archive.getinfo("word/document.xml")
            if document_info.file_size > MAX_DOCX_XML_BYTES:
                raise ResumeExtractionError("document_too_large")
            document_xml = archive.read(document_info)

        if b"<!DOCTYPE" in document_xml.upper() or b"<!ENTITY" in document_xml.upper():
            raise ResumeExtractionError("invalid_document")
        root = ElementTree.fromstring(document_xml)
        paragraphs: list[str] = []
        character_count = 0
        for paragraph in root.iter(f"{WORD_NAMESPACE}p"):
            text_value = "".join(node.text or "" for node in paragraph.iter(f"{WORD_NAMESPACE}t"))
            if not text_value:
                continue
            paragraphs.append(text_value[:MAX_EXTRACTED_CHARACTERS - character_count])
            character_count += len(text_value)
            if character_count >= MAX_EXTRACTED_CHARACTERS:
                break
        if not paragraphs or len(paragraphs) > 20_000:
            raise ResumeExtractionError("no_extractable_text")
        return "\n".join(paragraphs)
    except ResumeExtractionError:
        raise
    except (BadZipFile, KeyError, ElementTree.ParseError, OSError) as exception:
        raise ResumeExtractionError("invalid_document") from exception
