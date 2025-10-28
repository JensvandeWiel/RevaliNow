using System;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RevaliNow.Server.Migrations
{
    /// <inheritdoc />
    [Migration("20251028184752_AddIsCompletedFrequencyValidFunction"), DbContext(typeof(Application.ApplicationDbContext))]
    public partial class AddFinishedExerciseTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Create function to validate CompletedFrequencyPerDay
            migrationBuilder.Sql(@"
                CREATE FUNCTION dbo.fnIsCompletedFrequencyValid(
                    @ExercisePlanId INT,
                    @CompletedFrequencyPerDay BIGINT
                )
                RETURNS BIT
                AS
                BEGIN
                    DECLARE @PlannedFrequency BIGINT;
                    SELECT @PlannedFrequency = FrequencyPerDay FROM ExercisePlans WHERE Id = @ExercisePlanId;
                    
                    IF @CompletedFrequencyPerDay <= @PlannedFrequency
                        RETURN 1;
                    RETURN 0;
                END;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP FUNCTION dbo.fnIsCompletedFrequencyValid;");
        }
    }
}

