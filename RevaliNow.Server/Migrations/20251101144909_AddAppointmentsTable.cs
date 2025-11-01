using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RevaliNow.Server.Migrations
{
    /// <inheritdoc />
    public partial class AddAppointmentsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_PatientHasPatientRole2",
                table: "PatientRevalidationDoctors");

            migrationBuilder.DropCheckConstraint(
                name: "CK_RevalidationDoctorHasDoctorRole1",
                table: "PatientRevalidationDoctors");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PatientHasPatientRole1",
                table: "PainIndications");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PatientHasPatientRole",
                table: "ExercisePlans");

            migrationBuilder.DropCheckConstraint(
                name: "CK_RevalidationDoctorHasDoctorRole",
                table: "ExercisePlans");

            migrationBuilder.CreateTable(
                name: "Appointments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DurationInMinutes = table.Column<long>(type: "bigint", nullable: false),
                    AppointmentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PatientId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RevalidationDoctorId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Appointments", x => x.Id);
                    table.CheckConstraint("CK_Appointment_AppointmentType_NotEmpty", "LEN([AppointmentType]) > 0");
                    table.CheckConstraint("CK_Appointment_PatientAndDoctorDiffer", "[RevalidationDoctorId] <> [PatientId]");
                    table.CheckConstraint("CK_PatientHasPatientRole", "dbo.fnIsUserInRole([PatientId], 'Patient') = 1");
                    table.CheckConstraint("CK_RevalidationDoctorHasDoctorRole", "dbo.fnIsUserInRole([RevalidationDoctorId], 'RevalidationDoctor') = 1");
                    table.ForeignKey(
                        name: "FK_Appointments_AspNetUsers_PatientId",
                        column: x => x.PatientId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Appointments_AspNetUsers_RevalidationDoctorId",
                        column: x => x.RevalidationDoctorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.AddCheckConstraint(
                name: "CK_PatientHasPatientRole3",
                table: "PatientRevalidationDoctors",
                sql: "dbo.fnIsUserInRole([PatientId], 'Patient') = 1");

            migrationBuilder.AddCheckConstraint(
                name: "CK_RevalidationDoctorHasDoctorRole2",
                table: "PatientRevalidationDoctors",
                sql: "dbo.fnIsUserInRole([RevalidationDoctorId], 'RevalidationDoctor') = 1");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PatientHasPatientRole2",
                table: "PainIndications",
                sql: "dbo.fnIsUserInRole([PatientId], 'Patient') = 1");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PatientHasPatientRole1",
                table: "ExercisePlans",
                sql: "dbo.fnIsUserInRole([PatientId], 'Patient') = 1");

            migrationBuilder.AddCheckConstraint(
                name: "CK_RevalidationDoctorHasDoctorRole1",
                table: "ExercisePlans",
                sql: "dbo.fnIsUserInRole([RevalidationDoctorId], 'RevalidationDoctor') = 1");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_PatientId",
                table: "Appointments",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_RevalidationDoctorId",
                table: "Appointments",
                column: "RevalidationDoctorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Appointments");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PatientHasPatientRole3",
                table: "PatientRevalidationDoctors");

            migrationBuilder.DropCheckConstraint(
                name: "CK_RevalidationDoctorHasDoctorRole2",
                table: "PatientRevalidationDoctors");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PatientHasPatientRole2",
                table: "PainIndications");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PatientHasPatientRole1",
                table: "ExercisePlans");

            migrationBuilder.DropCheckConstraint(
                name: "CK_RevalidationDoctorHasDoctorRole1",
                table: "ExercisePlans");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PatientHasPatientRole2",
                table: "PatientRevalidationDoctors",
                sql: "dbo.fnIsUserInRole([PatientId], 'Patient') = 1");

            migrationBuilder.AddCheckConstraint(
                name: "CK_RevalidationDoctorHasDoctorRole1",
                table: "PatientRevalidationDoctors",
                sql: "dbo.fnIsUserInRole([RevalidationDoctorId], 'RevalidationDoctor') = 1");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PatientHasPatientRole1",
                table: "PainIndications",
                sql: "dbo.fnIsUserInRole([PatientId], 'Patient') = 1");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PatientHasPatientRole",
                table: "ExercisePlans",
                sql: "dbo.fnIsUserInRole([PatientId], 'Patient') = 1");

            migrationBuilder.AddCheckConstraint(
                name: "CK_RevalidationDoctorHasDoctorRole",
                table: "ExercisePlans",
                sql: "dbo.fnIsUserInRole([RevalidationDoctorId], 'RevalidationDoctor') = 1");
        }
    }
}
