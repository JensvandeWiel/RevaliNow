using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RevaliNow.Server.Migrations
{
    /// <inheritdoc />
    public partial class AddExercisePlanTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_PatientHasPatientRole",
                table: "PainIndications");

            migrationBuilder.CreateTable(
                name: "ExercisePlans",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ExerciseId = table.Column<int>(type: "int", nullable: false),
                    RevalidationDoctorId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Repetitions = table.Column<long>(type: "bigint", nullable: false),
                    Sets = table.Column<long>(type: "bigint", nullable: false),
                    FrequencyPerDay = table.Column<long>(type: "bigint", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExercisePlans", x => x.Id);
                    table.CheckConstraint("CK_ExercisePlan_StartDate_Before_EndDate", "[StartDate] < [EndDate]");
                    table.CheckConstraint("CK_FrequencyPerDay_Positive", "[FrequencyPerDay] > 0");
                    table.CheckConstraint("CK_Notes_NotEmptyWhenNotNull", "([Notes] IS NULL) OR (LEN([Notes]) > 0)");
                    table.CheckConstraint("CK_PatientHasPatientRole", "dbo.fnIsUserInRole([PatientId], 'Patient') = 1");
                    table.CheckConstraint("CK_Repetitions_Positive", "[Repetitions] > 0");
                    table.CheckConstraint("CK_RevalidationDoctorAndPatientDiffer", "[RevalidationDoctorId] <> [PatientId]");
                    table.CheckConstraint("CK_RevalidationDoctorHasDoctorRole", "dbo.fnIsUserInRole([RevalidationDoctorId], 'RevalidationDoctor') = 1");
                    table.CheckConstraint("CK_Sets_Positive", "[Sets] > 0");
                    table.ForeignKey(
                        name: "FK_ExercisePlans_AspNetUsers_PatientId",
                        column: x => x.PatientId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ExercisePlans_AspNetUsers_RevalidationDoctorId",
                        column: x => x.RevalidationDoctorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ExercisePlans_Exercises_ExerciseId",
                        column: x => x.ExerciseId,
                        principalTable: "Exercises",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.AddCheckConstraint(
                name: "CK_PatientHasPatientRole1",
                table: "PainIndications",
                sql: "dbo.fnIsUserInRole([PatientId], 'Patient') = 1");

            migrationBuilder.CreateIndex(
                name: "IX_ExercisePlans_ExerciseId",
                table: "ExercisePlans",
                column: "ExerciseId");

            migrationBuilder.CreateIndex(
                name: "IX_ExercisePlans_PatientId",
                table: "ExercisePlans",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_ExercisePlans_RevalidationDoctorId",
                table: "ExercisePlans",
                column: "RevalidationDoctorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ExercisePlans");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PatientHasPatientRole1",
                table: "PainIndications");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PatientHasPatientRole",
                table: "PainIndications",
                sql: "dbo.fnIsUserInRole([PatientId], 'Patient') = 1");
        }
    }
}
