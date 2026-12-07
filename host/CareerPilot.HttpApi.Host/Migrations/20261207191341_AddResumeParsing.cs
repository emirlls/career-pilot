using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CareerPilot.Migrations
{
    /// <inheritdoc />
    public partial class AddResumeParsing : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "deleter_id",
                schema: "career_pilot",
                table: "resume_documents");

            migrationBuilder.DropColumn(
                name: "deletion_time",
                schema: "career_pilot",
                table: "resume_documents");

            migrationBuilder.DropColumn(
                name: "is_deleted",
                schema: "career_pilot",
                table: "resume_documents");

            migrationBuilder.DropColumn(
                name: "last_modification_time",
                schema: "career_pilot",
                table: "resume_documents");

            migrationBuilder.DropColumn(
                name: "last_modifier_id",
                schema: "career_pilot",
                table: "resume_documents");

            migrationBuilder.AddColumn<int>(
                name: "current_parse_version",
                schema: "career_pilot",
                table: "resume_documents",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "resume_parses",
                schema: "career_pilot",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    resume_document_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    version = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    extracted_text_blob_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    parsed_result_json = table.Column<string>(type: "text", nullable: true),
                    model_name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    prompt_version = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    failure_code = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    attempt_count = table.Column<int>(type: "integer", nullable: false),
                    next_attempt_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    started_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    completed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    extra_properties = table.Column<string>(type: "text", nullable: false),
                    concurrency_stamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    creation_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    creator_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_resume_parses", x => x.id);
                    table.ForeignKey(
                        name: "fk_resume_parses_resume_documents_resume_document_id",
                        column: x => x.resume_document_id,
                        principalSchema: "career_pilot",
                        principalTable: "resume_documents",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_resume_parses_resume_document_id_version",
                schema: "career_pilot",
                table: "resume_parses",
                columns: new[] { "resume_document_id", "version" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_resume_parses_status_next_attempt_at_creation_time",
                schema: "career_pilot",
                table: "resume_parses",
                columns: new[] { "status", "next_attempt_at", "creation_time" });

            migrationBuilder.CreateIndex(
                name: "ix_resume_parses_user_id_resume_document_id_version",
                schema: "career_pilot",
                table: "resume_parses",
                columns: new[] { "user_id", "resume_document_id", "version" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "resume_parses",
                schema: "career_pilot");

            migrationBuilder.DropColumn(
                name: "current_parse_version",
                schema: "career_pilot",
                table: "resume_documents");

            migrationBuilder.AddColumn<Guid>(
                name: "deleter_id",
                schema: "career_pilot",
                table: "resume_documents",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "deletion_time",
                schema: "career_pilot",
                table: "resume_documents",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "is_deleted",
                schema: "career_pilot",
                table: "resume_documents",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "last_modification_time",
                schema: "career_pilot",
                table: "resume_documents",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "last_modifier_id",
                schema: "career_pilot",
                table: "resume_documents",
                type: "uuid",
                nullable: true);
        }
    }
}
