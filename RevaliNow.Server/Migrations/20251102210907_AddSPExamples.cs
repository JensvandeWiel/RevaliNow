using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using RevaliNow.Server.Application;

#nullable disable

namespace RevaliNow.Server.Migrations
{
    /// <inheritdoc />
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20251102210907_AddSPExamples")]
    public partial class AddSPExamples : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Create a simple example stored procedure
            migrationBuilder.Sql(@"
                CREATE PROCEDURE spGetExerciseStats
                    @ExercisePlanId INT
                AS
                BEGIN
                    SET NOCOUNT ON;
                    
                    SELECT 
                        ep.Id,
                        ep.ExerciseName,
                        COUNT(fe.Id) AS TotalCompleted,
                        AVG(CAST(fe.Duration AS FLOAT)) AS AvgDuration
                    FROM ExercisePlans ep
                    LEFT JOIN FinishedExercises fe ON ep.Id = fe.ExercisePlanId
                    WHERE ep.Id = @ExercisePlanId
                    GROUP BY ep.Id, ep.ExerciseName;
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Drop the stored procedure
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS spGetExerciseStats;");
        }
    }
}
