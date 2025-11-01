using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RevaliNow.Server.Migrations
{
    /// <inheritdoc />
    public partial class AddNotesTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_PatientHasPatientRole3",
                table: "PatientRevalidationDoctors");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PatientHasPatientRole2",
                table: "PainIndications");

            migrationBuilder.CreateTable(
                name: "Notes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notes", x => x.Id);
                    table.CheckConstraint("CK_Note_Content_NotEmpty", "LEN([Content]) > 0");
                    table.CheckConstraint("CK_PatientHasPatientRole2", "dbo.fnIsUserInRole([PatientId], 'Patient') = 1");
                    table.ForeignKey(
                        name: "FK_Notes_AspNetUsers_PatientId",
                        column: x => x.PatientId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.AddCheckConstraint(
                name: "CK_PatientHasPatientRole4",
                table: "PatientRevalidationDoctors",
                sql: "dbo.fnIsUserInRole([PatientId], 'Patient') = 1");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PatientHasPatientRole3",
                table: "PainIndications",
                sql: "dbo.fnIsUserInRole([PatientId], 'Patient') = 1");

            migrationBuilder.CreateIndex(
                name: "IX_Notes_PatientId",
                table: "Notes",
                column: "PatientId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Notes");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PatientHasPatientRole4",
                table: "PatientRevalidationDoctors");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PatientHasPatientRole3",
                table: "PainIndications");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PatientHasPatientRole3",
                table: "PatientRevalidationDoctors",
                sql: "dbo.fnIsUserInRole([PatientId], 'Patient') = 1");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PatientHasPatientRole2",
                table: "PainIndications",
                sql: "dbo.fnIsUserInRole([PatientId], 'Patient') = 1");
        }
    }
}
