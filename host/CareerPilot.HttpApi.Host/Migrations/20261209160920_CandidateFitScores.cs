using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CareerPilot.Migrations
{
    /// <inheritdoc />
    public partial class CandidateFitScores : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "candidate_fit_scores",
                schema: "career_pilot",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: true),
                    pipeline_entry_id = table.Column<Guid>(type: "uuid", nullable: false),
                    candidate_id = table.Column<Guid>(type: "uuid", nullable: false),
                    job_id = table.Column<Guid>(type: "uuid", nullable: false),
                    candidate_resume_id = table.Column<Guid>(type: "uuid", nullable: false),
                    criteria_hash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    scoring_version = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    overall_score = table.Column<int>(type: "integer", nullable: true),
                    semantic_matching_used = table.Column<bool>(type: "boolean", nullable: false),
                    result_json = table.Column<string>(type: "character varying(262144)", maxLength: 262144, nullable: false),
                    scored_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    extra_properties = table.Column<string>(type: "text", nullable: false),
                    concurrency_stamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    creation_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    creator_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_candidate_fit_scores", x => x.id);
                    table.ForeignKey(
                        name: "fk_candidate_fit_scores_candidate_pipeline_entries_pipeline_en~",
                        column: x => x.pipeline_entry_id,
                        principalSchema: "career_pilot",
                        principalTable: "candidate_pipeline_entries",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_candidate_fit_scores_job_id",
                schema: "career_pilot",
                table: "candidate_fit_scores",
                column: "job_id");

            migrationBuilder.CreateIndex(
                name: "ix_candidate_fit_scores_pipeline_entry_id",
                schema: "career_pilot",
                table: "candidate_fit_scores",
                column: "pipeline_entry_id",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "candidate_fit_scores",
                schema: "career_pilot");
        }
    }
}
