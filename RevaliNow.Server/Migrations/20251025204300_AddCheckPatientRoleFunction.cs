using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using RevaliNow.Server.Application;

#nullable disable


namespace RevaliNow.Server.Migrations
{
    /// <inheritdoc />
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20251025204300_AddCheckPatientRoleFunction")]
    public class AddCheckPatientRoleFunction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Create a function that checks if a user has a specific role
            migrationBuilder.Sql(@"
                CREATE FUNCTION [dbo].[fnIsUserInRole](@UserId NVARCHAR(450), @RoleName NVARCHAR(256))
                RETURNS BIT
                AS
                BEGIN
                    DECLARE @Result BIT = 0;
                    
                    SELECT @Result = CASE 
                        WHEN EXISTS (
                            SELECT 1 
                            FROM [AspNetUserRoles] ur
                            INNER JOIN [AspNetRoles] r ON ur.[RoleId] = r.[Id]
                            WHERE ur.[UserId] = @UserId 
                            AND r.[Name] = @RoleName
                        ) THEN 1
                        ELSE 0
                    END;
                    
                    RETURN @Result;
                END;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                DROP FUNCTION IF EXISTS [dbo].[fnIsUserInRole];
            ");
        }
    }
}
