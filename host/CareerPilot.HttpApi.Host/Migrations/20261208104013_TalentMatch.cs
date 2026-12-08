using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CareerPilot.Migrations
{
    /// <inheritdoc />
    public partial class TalentMatch : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "candidates",
                schema: "career_pilot",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    full_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    phone = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    location = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    headline = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    source = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    source_detail = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    tags_json = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    current_resume_id = table.Column<Guid>(type: "uuid", nullable: true),
                    extra_properties = table.Column<string>(type: "text", nullable: false),
                    concurrency_stamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    creation_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    creator_id = table.Column<Guid>(type: "uuid", nullable: true),
                    last_modification_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    last_modifier_id = table.Column<Guid>(type: "uuid", nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleter_id = table.Column<Guid>(type: "uuid", nullable: true),
                    deletion_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_candidates", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "talent_audit_entries",
                schema: "career_pilot",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    candidate_id = table.Column<Guid>(type: "uuid", nullable: true),
                    actor_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    action = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    occurred_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    target_id = table.Column<Guid>(type: "uuid", nullable: true),
                    details = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_talent_audit_entries", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "candidate_notes",
                schema: "career_pilot",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    candidate_id = table.Column<Guid>(type: "uuid", nullable: false),
                    author_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    content = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    last_edited_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    extra_properties = table.Column<string>(type: "text", nullable: false),
                    concurrency_stamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    creation_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    creator_id = table.Column<Guid>(type: "uuid", nullable: true),
                    last_modification_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    last_modifier_id = table.Column<Guid>(type: "uuid", nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleter_id = table.Column<Guid>(type: "uuid", nullable: true),
                    deletion_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_candidate_notes", x => x.id);
                    table.ForeignKey(
                        name: "fk_candidate_notes_candidates_candidate_id",
                        column: x => x.candidate_id,
                        principalSchema: "career_pilot",
                        principalTable: "candidates",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "candidate_pipeline_entries",
                schema: "career_pilot",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    candidate_id = table.Column<Guid>(type: "uuid", nullable: false),
                    job_id = table.Column<Guid>(type: "uuid", nullable: false),
                    stage = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    extra_properties = table.Column<string>(type: "text", nullable: false),
                    concurrency_stamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    creation_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    creator_id = table.Column<Guid>(type: "uuid", nullable: true),
                    last_modification_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    last_modifier_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_candidate_pipeline_entries", x => x.id);
                    table.ForeignKey(
                        name: "fk_candidate_pipeline_entries_candidates_candidate_id",
                        column: x => x.candidate_id,
                        principalSchema: "career_pilot",
                        principalTable: "candidates",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_candidate_pipeline_entries_jobs_job_id",
                        column: x => x.job_id,
                        principalSchema: "career_pilot",
                        principalTable: "jobs",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "candidate_resumes",
                schema: "career_pilot",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    candidate_id = table.Column<Guid>(type: "uuid", nullable: false),
                    version = table.Column<int>(type: "integer", nullable: false),
                    file_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    content_type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    blob_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    sha256 = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    uploaded_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    size_in_bytes = table.Column<long>(type: "bigint", nullable: false),
                    uploaded_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    parse_status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    extracted_text_blob_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    parsed_result_json = table.Column<string>(type: "text", nullable: true),
                    model_name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    prompt_version = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    failure_code = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    attempt_count = table.Column<int>(type: "integer", nullable: false),
                    next_attempt_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    started_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    parsed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    approved_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    approved_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    index_status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    index_attempt_count = table.Column<int>(type: "integer", nullable: false),
                    index_next_attempt_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    index_started_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    indexed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    embedding_model = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    index_failure_code = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    extra_properties = table.Column<string>(type: "text", nullable: false),
                    concurrency_stamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    creation_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    creator_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_candidate_resumes", x => x.id);
                    table.ForeignKey(
                        name: "fk_candidate_resumes_candidates_candidate_id",
                        column: x => x.candidate_id,
                        principalSchema: "career_pilot",
                        principalTable: "candidates",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "candidate_evaluations",
                schema: "career_pilot",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    pipeline_entry_id = table.Column<Guid>(type: "uuid", nullable: false),
                    candidate_id = table.Column<Guid>(type: "uuid", nullable: false),
                    job_id = table.Column<Guid>(type: "uuid", nullable: false),
                    evaluator_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    recommendation = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    summary = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    criteria_json = table.Column<string>(type: "character varying(16000)", maxLength: 16000, nullable: false),
                    extra_properties = table.Column<string>(type: "text", nullable: false),
                    concurrency_stamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    creation_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    creator_id = table.Column<Guid>(type: "uuid", nullable: true),
                    last_modification_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    last_modifier_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_candidate_evaluations", x => x.id);
                    table.ForeignKey(
                        name: "fk_candidate_evaluations_candidate_pipeline_entries_pipeline_e~",
                        column: x => x.pipeline_entry_id,
                        principalSchema: "career_pilot",
                        principalTable: "candidate_pipeline_entries",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "candidate_pipeline_stage_changes",
                schema: "career_pilot",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    pipeline_entry_id = table.Column<Guid>(type: "uuid", nullable: false),
                    stage = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    changed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    changed_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    note = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_candidate_pipeline_stage_changes", x => x.id);
                    table.ForeignKey(
                        name: "fk_candidate_pipeline_stage_changes_candidate_pipeline_entries~",
                        column: x => x.pipeline_entry_id,
                        principalSchema: "career_pilot",
                        principalTable: "candidate_pipeline_entries",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_candidate_evaluations_candidate_id",
                schema: "career_pilot",
                table: "candidate_evaluations",
                column: "candidate_id");

            migrationBuilder.CreateIndex(
                name: "ix_candidate_evaluations_pipeline_entry_id_evaluator_user_id",
                schema: "career_pilot",
                table: "candidate_evaluations",
                columns: new[] { "pipeline_entry_id", "evaluator_user_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_candidate_notes_candidate_id_creation_time",
                schema: "career_pilot",
                table: "candidate_notes",
                columns: new[] { "candidate_id", "creation_time" });

            migrationBuilder.CreateIndex(
                name: "ix_candidate_pipeline_entries_candidate_id_job_id",
                schema: "career_pilot",
                table: "candidate_pipeline_entries",
                columns: new[] { "candidate_id", "job_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_candidate_pipeline_entries_job_id_stage",
                schema: "career_pilot",
                table: "candidate_pipeline_entries",
                columns: new[] { "job_id", "stage" });

            migrationBuilder.CreateIndex(
                name: "ix_candidate_pipeline_stage_changes_pipeline_entry_id_changed_~",
                schema: "career_pilot",
                table: "candidate_pipeline_stage_changes",
                columns: new[] { "pipeline_entry_id", "changed_at" });

            migrationBuilder.CreateIndex(
                name: "ix_candidate_resumes_candidate_id_version",
                schema: "career_pilot",
                table: "candidate_resumes",
                columns: new[] { "candidate_id", "version" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_candidate_resumes_index_status_index_next_attempt_at",
                schema: "career_pilot",
                table: "candidate_resumes",
                columns: new[] { "index_status", "index_next_attempt_at" });

            migrationBuilder.CreateIndex(
                name: "ix_candidate_resumes_parse_status_next_attempt_at",
                schema: "career_pilot",
                table: "candidate_resumes",
                columns: new[] { "parse_status", "next_attempt_at" });

            migrationBuilder.CreateIndex(
                name: "ix_candidates_tenant_id_email",
                schema: "career_pilot",
                table: "candidates",
                columns: new[] { "tenant_id", "email" });

            migrationBuilder.CreateIndex(
                name: "ix_candidates_tenant_id_status_last_modification_time",
                schema: "career_pilot",
                table: "candidates",
                columns: new[] { "tenant_id", "status", "last_modification_time" });

            migrationBuilder.CreateIndex(
                name: "ix_talent_audit_entries_tenant_id_candidate_id_occurred_at",
                schema: "career_pilot",
                table: "talent_audit_entries",
                columns: new[] { "tenant_id", "candidate_id", "occurred_at" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "candidate_evaluations",
                schema: "career_pilot");

            migrationBuilder.DropTable(
                name: "candidate_notes",
                schema: "career_pilot");

            migrationBuilder.DropTable(
                name: "candidate_pipeline_stage_changes",
                schema: "career_pilot");

            migrationBuilder.DropTable(
                name: "candidate_resumes",
                schema: "career_pilot");

            migrationBuilder.DropTable(
                name: "talent_audit_entries",
                schema: "career_pilot");

            migrationBuilder.DropTable(
                name: "candidate_pipeline_entries",
                schema: "career_pilot");

            migrationBuilder.DropTable(
                name: "candidates",
                schema: "career_pilot");
        }
    }
}
