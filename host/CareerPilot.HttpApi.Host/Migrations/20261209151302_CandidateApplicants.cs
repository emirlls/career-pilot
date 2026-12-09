using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CareerPilot.Migrations
{
    /// <inheritdoc />
    public partial class CandidateApplicants : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "applicant_user_id",
                schema: "career_pilot",
                table: "candidates",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_candidates_tenant_id_applicant_user_id",
                schema: "career_pilot",
                table: "candidates",
                columns: new[] { "tenant_id", "applicant_user_id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_candidates_tenant_id_applicant_user_id",
                schema: "career_pilot",
                table: "candidates");

            migrationBuilder.DropColumn(
                name: "applicant_user_id",
                schema: "career_pilot",
                table: "candidates");
        }
    }
}
