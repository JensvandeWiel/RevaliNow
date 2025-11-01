using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RevaliNow.Server.Migrations
{
    /// <inheritdoc />
    public partial class MakePainExplanationOptional : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_ExplanationNotEmpty",
                table: "PainIndications");

            migrationBuilder.AlterColumn<string>(
                name: "Explanation",
                table: "PainIndications",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Explanation",
                table: "PainIndications",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_ExplanationNotEmpty",
                table: "PainIndications",
                sql: "LEN([Explanation]) > 0");
        }
    }
}
