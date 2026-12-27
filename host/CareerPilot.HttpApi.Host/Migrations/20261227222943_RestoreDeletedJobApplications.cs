using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CareerPilot.Migrations
{
    /// <summary>
    /// Applications could once be deleted by their owner, which left the company's pipeline entry behind: the user no
    /// longer saw the application and could not apply again. Brings those records back. An entry whose candidate was
    /// unlinked, because the user deleted their personal data, matches nobody and stays as it is.
    /// </summary>
    public partial class RestoreDeletedJobApplications : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                UPDATE career_pilot.job_applications AS application
                SET is_deleted = FALSE, deleter_id = NULL, deletion_time = NULL
                WHERE application.is_deleted
                  AND EXISTS (
                      SELECT 1
                      FROM career_pilot.candidate_pipeline_entries AS entry
                      JOIN career_pilot.candidates AS candidate ON candidate.id = entry.candidate_id
                      WHERE entry.job_id = application.job_id
                        AND candidate.applicant_user_id = application.user_id)
                  AND NOT EXISTS (
                      SELECT 1
                      FROM career_pilot.job_applications AS active
                      WHERE active.user_id = application.user_id
                        AND active.job_id = application.job_id
                        AND NOT active.is_deleted);
                """);
        }

        /// <summary>Restored records are ordinary applications again, so there is nothing to undo.</summary>
        protected override void Down(MigrationBuilder migrationBuilder)
        {
        }
    }
}
