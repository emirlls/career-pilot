from io import BytesIO
from unittest import TestCase
from zipfile import ZIP_DEFLATED, ZipFile

from pydantic import ValidationError

from app.resume_parser import ResumeExtractionError, extract_resume_text
from app.resume_schemas import ResumeExperience


class ResumeParserTests(TestCase):
    def test_extracts_docx_paragraph_text(self) -> None:
        document = BytesIO()
        with ZipFile(document, "w", ZIP_DEFLATED) as archive:
            archive.writestr("[Content_Types].xml", "<Types/>")
            archive.writestr(
                "word/document.xml",
                """<w:document xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main">
                    <w:body><w:p><w:r><w:t>Ada Yılmaz</w:t></w:r></w:p>
                    <w:p><w:r><w:t>Senior Engineer</w:t></w:r></w:p></w:body></w:document>""",
            )

        text = extract_resume_text("resume.docx", document.getvalue())

        self.assertEqual("Ada Yılmaz\nSenior Engineer", text)

    def test_rejects_extension_signature_mismatch(self) -> None:
        with self.assertRaises(ResumeExtractionError):
            extract_resume_text("resume.pdf", b"PK\x03\x04not-a-pdf")

    def test_rejects_zip_with_excessive_compression_ratio(self) -> None:
        document = BytesIO()
        with ZipFile(document, "w", ZIP_DEFLATED) as archive:
            archive.writestr("[Content_Types].xml", "<Types/>")
            archive.writestr("word/document.xml", "x" * 150_000)

        with self.assertRaises(ResumeExtractionError):
            extract_resume_text("resume.docx", document.getvalue())

    def test_rejects_docx_without_document_xml(self) -> None:
        document = BytesIO()
        with ZipFile(document, "w", ZIP_DEFLATED) as archive:
            archive.writestr("[Content_Types].xml", "<Types/>")

        with self.assertRaises(ResumeExtractionError):
            extract_resume_text("resume.docx", document.getvalue())

    def test_resume_schema_rejects_invalid_month(self) -> None:
        with self.assertRaises(ValidationError):
            ResumeExperience(start_date="2022-15")

    def test_resume_schema_rejects_reversed_date_range(self) -> None:
        with self.assertRaises(ValidationError):
            ResumeExperience(start_date="2024-01", end_date="2023-12")
