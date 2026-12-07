using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CareerPilot.Migrations
{
    /// <inheritdoc />
    public partial class TrackResumeProfileApplication : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "profile_applied_at",
                schema: "career_pilot",
                table: "resume_parses",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "profile_applied_fields_json",
                schema: "career_pilot",
                table: "resume_parses",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "[]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "profile_applied_at",
                schema: "career_pilot",
                table: "resume_parses");

            migrationBuilder.DropColumn(
                name: "profile_applied_fields_json",
                schema: "career_pilot",
                table: "resume_parses");
        }
    }
}
