using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RevaliNow.Server.Migrations
{
    /// <inheritdoc />
    public partial class AddFinishedExercisesTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FinishedExercises",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExercisePlanId = table.Column<int>(type: "int", nullable: false),
                    CompletionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CompletedFrequencyPerDay = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FinishedExercises", x => x.Id);
                    table.CheckConstraint("CK_CompletedFrequencyPerDay_NotExceedPlanned", "dbo.fnIsCompletedFrequencyValid([ExercisePlanId], [CompletedFrequencyPerDay]) = 1");
                    table.CheckConstraint("CK_CompletedFrequencyPerDay_Positive", "[CompletedFrequencyPerDay] > 0");
                    table.ForeignKey(
                        name: "FK_FinishedExercises_ExercisePlans_ExercisePlanId",
                        column: x => x.ExercisePlanId,
                        principalTable: "ExercisePlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FinishedExercises_ExercisePlanId",
                table: "FinishedExercises",
                column: "ExercisePlanId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FinishedExercises");
        }
    }
}
