using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RevaliNow.Server.Migrations
{
    /// <inheritdoc />
    public partial class AddPatientRevalidationDoctorTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PatientRevalidationDoctors",
                columns: table => new
                {
                    PatientId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RevalidationDoctorId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientRevalidationDoctors", x => new { x.PatientId, x.RevalidationDoctorId });
                    table.CheckConstraint("CK_PatientAndDoctorDiffer", "[PatientId] <> [RevalidationDoctorId]");
                    table.CheckConstraint("CK_PatientHasPatientRole2", "dbo.fnIsUserInRole([PatientId], 'Patient') = 1");
                    table.CheckConstraint("CK_RevalidationDoctorHasDoctorRole1", "dbo.fnIsUserInRole([RevalidationDoctorId], 'RevalidationDoctor') = 1");
                    table.ForeignKey(
                        name: "FK_PatientRevalidationDoctors_AspNetUsers_PatientId",
                        column: x => x.PatientId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PatientRevalidationDoctors_AspNetUsers_RevalidationDoctorId",
                        column: x => x.RevalidationDoctorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_PatientRevalidationDoctors_PatientId",
                table: "PatientRevalidationDoctors",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientRevalidationDoctors_RevalidationDoctorId",
                table: "PatientRevalidationDoctors",
                column: "RevalidationDoctorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PatientRevalidationDoctors");
        }
    }
}
