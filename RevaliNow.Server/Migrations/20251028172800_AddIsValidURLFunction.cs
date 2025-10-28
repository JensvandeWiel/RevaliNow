using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using RevaliNow.Server.Application;

#nullable disable


namespace RevaliNow.Server.Migrations
{
    /// <inheritdoc />
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20251028172800_AddIsValidURLFunction")]
    public class AddIsValidURLFunction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Create a function that validates URLs using regex pattern:
            // https?:\/\/(www\.)?[-a-zA-Z0-9@:%._\+~#=]{1,256}\.[a-zA-Z0-9()]{1,6}\b([-a-zA-Z0-9()@:%_\+.~#?&//=]*)
            // @language sql
            migrationBuilder.Sql(@"
                CREATE FUNCTION [dbo].[fnIsValidURL] (@Url NVARCHAR(MAX))
                RETURNS INT
                AS
                BEGIN
                    DECLARE @Pattern NVARCHAR(MAX);
                    DECLARE @AfterProtocol NVARCHAR(MAX);
                    DECLARE @DomainPart NVARCHAR(MAX);
                    DECLARE @DomainEndPos INT;
                    DECLARE @SlashPos INT;
                    DECLARE @QuestionPos INT;
                    DECLARE @HashPos INT;
                    DECLARE @FirstDotPos INT;
                    DECLARE @LastDotPos INT;
                    DECLARE @TldPart NVARCHAR(MAX);
                    DECLARE @i INT;
                    DECLARE @char CHAR(1);
                    
                    -- Check if URL starts with http:// or https://
                    IF @Url NOT LIKE 'http://%' AND @Url NOT LIKE 'https://%'
                        RETURN 0;
                    
                    -- Extract the part after protocol
                    IF @Url LIKE 'https://%'
                        SET @AfterProtocol = SUBSTRING(@Url, 9, LEN(@Url));
                    ELSE
                        SET @AfterProtocol = SUBSTRING(@Url, 8, LEN(@Url));
                    
                    -- Find the end of domain part (before /, ?, or #)
                    SET @SlashPos = CHARINDEX('/', @AfterProtocol);
                    SET @QuestionPos = CHARINDEX('?', @AfterProtocol);
                    SET @HashPos = CHARINDEX('#', @AfterProtocol);
                    
                    SET @DomainEndPos = LEN(@AfterProtocol) + 1;
                    IF @SlashPos > 0 SET @DomainEndPos = CASE WHEN @SlashPos < @DomainEndPos THEN @SlashPos ELSE @DomainEndPos END;
                    IF @QuestionPos > 0 SET @DomainEndPos = CASE WHEN @QuestionPos < @DomainEndPos THEN @QuestionPos ELSE @DomainEndPos END;
                    IF @HashPos > 0 SET @DomainEndPos = CASE WHEN @HashPos < @DomainEndPos THEN @HashPos ELSE @DomainEndPos END;
                    
                    SET @DomainPart = SUBSTRING(@AfterProtocol, 1, @DomainEndPos - 1);
                    
                    -- Domain must contain at least one dot
                    IF CHARINDEX('.', @DomainPart) = 0
                        RETURN 0;
                    
                    -- Find first and last dot
                    SET @FirstDotPos = CHARINDEX('.', @DomainPart);
                    SET @LastDotPos = LEN(@DomainPart) - CHARINDEX('.', REVERSE(@DomainPart)) + 1;
                    
                    -- Extract TLD (part after last dot)
                    SET @TldPart = SUBSTRING(@DomainPart, @LastDotPos + 1, LEN(@DomainPart));
                    
                    -- TLD must be 1-6 characters and contain only alphanumerics
                    IF LEN(@TldPart) < 1 OR LEN(@TldPart) > 6
                        RETURN 0;
                    
                    IF @TldPart LIKE '%[^a-zA-Z0-9()]%'
                        RETURN 0;
                    
                    -- Validate allowed characters in the entire URL
                    -- Allowed: http:// https:// . - _ @ % + ~ # = ? & / () and alphanumerics
                    SET @i = 1;
                    WHILE @i <= LEN(@Url)
                    BEGIN
                        SET @char = SUBSTRING(@Url, @i, 1);
                        -- Check if character is valid: alphanumeric or one of the allowed special chars
                        IF @char NOT LIKE '[a-zA-Z0-9:/.?=&#@_%+~#().-]'
                            RETURN 0;
                        SET @i = @i + 1;
                    END;
                    
                    RETURN 1;
                END;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                DROP FUNCTION IF EXISTS [dbo].[fnIsValidURL];
            ");
        }
    }
}
