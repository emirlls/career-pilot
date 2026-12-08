using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CareerPilot.Migrations
{
    /// <inheritdoc />
    public partial class CareerNotesAndInterviewPractices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "career_notes",
                schema: "career_pilot",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    job_id = table.Column<Guid>(type: "uuid", nullable: true),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    content = table.Column<string>(type: "character varying(8000)", maxLength: 8000, nullable: false),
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
                    table.PrimaryKey("pk_career_notes", x => x.id);
                    table.ForeignKey(
                        name: "fk_career_notes_jobs_job_id",
                        column: x => x.job_id,
                        principalSchema: "career_pilot",
                        principalTable: "jobs",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "interview_practices",
                schema: "career_pilot",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    job_id = table.Column<Guid>(type: "uuid", nullable: true),
                    target_role = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    language = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    requested_question_count = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    questions_task_id = table.Column<Guid>(type: "uuid", nullable: false),
                    failure_code = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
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
                    table.PrimaryKey("pk_interview_practices", x => x.id);
                    table.ForeignKey(
                        name: "fk_interview_practices_jobs_job_id",
                        column: x => x.job_id,
                        principalSchema: "career_pilot",
                        principalTable: "jobs",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "interview_questions",
                schema: "career_pilot",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    interview_practice_id = table.Column<Guid>(type: "uuid", nullable: false),
                    order = table.Column<int>(type: "integer", nullable: false),
                    text = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    category = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    answer = table.Column<string>(type: "character varying(6000)", maxLength: 6000, nullable: true),
                    answered_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    feedback_status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    feedback_task_id = table.Column<Guid>(type: "uuid", nullable: true),
                    feedback_json = table.Column<string>(type: "character varying(8000)", maxLength: 8000, nullable: true),
                    feedback_failure_code = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_interview_questions", x => x.id);
                    table.ForeignKey(
                        name: "fk_interview_questions_interview_practices_interview_practice_~",
                        column: x => x.interview_practice_id,
                        principalSchema: "career_pilot",
                        principalTable: "interview_practices",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_career_notes_job_id",
                schema: "career_pilot",
                table: "career_notes",
                column: "job_id");

            migrationBuilder.CreateIndex(
                name: "ix_career_notes_user_id_creation_time",
                schema: "career_pilot",
                table: "career_notes",
                columns: new[] { "user_id", "creation_time" });

            migrationBuilder.CreateIndex(
                name: "ix_interview_practices_job_id",
                schema: "career_pilot",
                table: "interview_practices",
                column: "job_id");

            migrationBuilder.CreateIndex(
                name: "ix_interview_practices_questions_task_id",
                schema: "career_pilot",
                table: "interview_practices",
                column: "questions_task_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_interview_practices_user_id_creation_time",
                schema: "career_pilot",
                table: "interview_practices",
                columns: new[] { "user_id", "creation_time" });

            migrationBuilder.CreateIndex(
                name: "ix_interview_questions_feedback_task_id",
                schema: "career_pilot",
                table: "interview_questions",
                column: "feedback_task_id");

            migrationBuilder.CreateIndex(
                name: "ix_interview_questions_interview_practice_id_order",
                schema: "career_pilot",
                table: "interview_questions",
                columns: new[] { "interview_practice_id", "order" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "career_notes",
                schema: "career_pilot");

            migrationBuilder.DropTable(
                name: "interview_questions",
                schema: "career_pilot");

            migrationBuilder.DropTable(
                name: "interview_practices",
                schema: "career_pilot");
        }
    }
}
