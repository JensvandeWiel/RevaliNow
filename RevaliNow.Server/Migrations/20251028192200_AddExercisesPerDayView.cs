using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RevaliNow.Server.Migrations
{
    /// <inheritdoc />
    [Migration("20251028200000_AddExercisesPerDayView")]
    [DbContext(typeof(Application.ApplicationDbContext))]
    public partial class AddExercisesPerDayView : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE VIEW vw_ExercisesPerDay AS
                SELECT 
                    ep.Id AS ExercisePlanId,
                    ep.PatientId,
                    ep.ExerciseId,
                    e.Name,
                    e.Description,
                    e.VideoUrl,
                    ep.RevalidationDoctorId,
                    CAST(d.Date AS DATE) AS Date,
                    ep.Repetitions,
                    ep.Sets,
                    ep.FrequencyPerDay,
                    ep.Notes,
                    ep.StartDate,
                    ep.EndDate,
                    ISNULL(SUM(CASE WHEN CAST(fe.CompletionDate AS DATE) = CAST(d.Date AS DATE) THEN fe.CompletedFrequencyPerDay ELSE 0 END), 0) AS FrequencyCompletedCount,
                    CAST(CASE WHEN ISNULL(SUM(CASE WHEN CAST(fe.CompletionDate AS DATE) = CAST(d.Date AS DATE) THEN fe.CompletedFrequencyPerDay ELSE 0 END),0) >= ep.FrequencyPerDay THEN 1 ELSE 0 END AS BIT) AS IsCompleted
                FROM ExercisePlans ep
                INNER JOIN Exercises e ON ep.ExerciseId = e.Id
                CROSS APPLY (
                    SELECT DATEADD(day, number, ep.StartDate) AS Date
                    FROM master.dbo.spt_values
                    WHERE type = 'P'
                    AND DATEADD(day, number, ep.StartDate) <= ep.EndDate
                ) d
                LEFT JOIN FinishedExercises fe ON ep.Id = fe.ExercisePlanId
                GROUP BY
                    ep.Id,
                    ep.PatientId,
                    ep.ExerciseId,
                    e.Name,
                    e.Description,
                    e.VideoUrl,
                    ep.RevalidationDoctorId,
                    CAST(d.Date AS DATE),
                    ep.Repetitions,
                    ep.Sets,
                    ep.FrequencyPerDay,
                    ep.Notes,
                    ep.StartDate,
                    ep.EndDate
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP VIEW IF EXISTS vw_ExercisesPerDay");
        }
    }
}
