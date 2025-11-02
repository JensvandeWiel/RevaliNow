using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using RevaliNow.Server.Application;

#nullable disable

namespace RevaliNow.Server.Migrations
{
    /// <inheritdoc />
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20251102180500_AddAuditTriggers")]
    public class AddAuditTriggers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Trigger voor FinishedExercise INSERT (oefening afvinken)
            migrationBuilder.Sql(@"
                CREATE TRIGGER [dbo].[TR_FinishedExercise_Insert_Audit]
                ON [dbo].[FinishedExercises]
                AFTER INSERT
                AS
                BEGIN
                    SET NOCOUNT ON;
                    
                    -- Log the audit entry
                    INSERT INTO [dbo].[AuditLogs] ([Timestamp], [ApplicationUserId], [Action])
                    SELECT 
                        GETUTCDATE(),
                        ep.[PatientId],
                        'Oefening afgevinkt op ' + CONVERT(VARCHAR(10), i.[CompletionDate], 120)
                    FROM inserted i
                    INNER JOIN [dbo].[ExercisePlans] ep ON i.[ExercisePlanId] = ep.[Id];
                END
            ");

            // Trigger voor FinishedExercise UPDATE (status wijziging)
            migrationBuilder.Sql(@"
                CREATE TRIGGER [dbo].[TR_FinishedExercise_Update_Audit]
                ON [dbo].[FinishedExercises]
                AFTER UPDATE
                AS
                BEGIN
                    SET NOCOUNT ON;
                    
                    -- Log the audit entry
                    INSERT INTO [dbo].[AuditLogs] ([Timestamp], [ApplicationUserId], [Action])
                    SELECT 
                        GETUTCDATE(),
                        ep.[PatientId],
                        'Oefening bijgewerkt: van ' + CAST(d.[CompletedFrequencyPerDay] AS NVARCHAR(MAX)) + ' naar ' + CAST(u.[CompletedFrequencyPerDay] AS NVARCHAR(MAX))
                    FROM inserted u
                    INNER JOIN deleted d ON u.[Id] = d.[Id]
                    INNER JOIN [dbo].[ExercisePlans] ep ON u.[ExercisePlanId] = ep.[Id];
                END
            ");

            // Trigger voor FinishedExercise DELETE (oefening terugzetten)
            migrationBuilder.Sql(@"
                CREATE TRIGGER [dbo].[TR_FinishedExercise_Delete_Audit]
                ON [dbo].[FinishedExercises]
                AFTER DELETE
                AS
                BEGIN
                    SET NOCOUNT ON;
                    
                    -- Log the audit entry before deletion
                    INSERT INTO [dbo].[AuditLogs] ([Timestamp], [ApplicationUserId], [Action])
                    SELECT 
                        GETUTCDATE(),
                        ep.[PatientId],
                        'Oefening teruggezet op ' + CONVERT(VARCHAR(10), d.[CompletionDate], 120)
                    FROM deleted d
                    INNER JOIN [dbo].[ExercisePlans] ep ON d.[ExercisePlanId] = ep.[Id];
                END
            ");

            // Trigger voor Note INSERT (logboekvoer toevoegen)
            migrationBuilder.Sql(@"
                CREATE TRIGGER [dbo].[TR_Note_Insert_Audit]
                ON [dbo].[Notes]
                AFTER INSERT
                AS
                BEGIN
                    SET NOCOUNT ON;
                    
                    -- Log the audit entry
                    INSERT INTO [dbo].[AuditLogs] ([Timestamp], [ApplicationUserId], [Action])
                    SELECT 
                        GETUTCDATE(),
                        i.[PatientId],
                        'Logboekinvoer toegevoegd'
                    FROM inserted i;
                END
            ");

            // Trigger voor Note UPDATE (logboekvoer bewerken)
            migrationBuilder.Sql(@"
                CREATE TRIGGER [dbo].[TR_Note_Update_Audit]
                ON [dbo].[Notes]
                AFTER UPDATE
                AS
                BEGIN
                    SET NOCOUNT ON;
                    
                    -- Log the audit entry
                    INSERT INTO [dbo].[AuditLogs] ([Timestamp], [ApplicationUserId], [Action])
                    SELECT 
                        GETUTCDATE(),
                        u.[PatientId],
                        'Logboekinvoer bewerkt'
                    FROM inserted u;
                END
            ");

            // Trigger voor Note DELETE (logboekvoer verwijderen)
            migrationBuilder.Sql(@"
                CREATE TRIGGER [dbo].[TR_Note_Delete_Audit]
                ON [dbo].[Notes]
                AFTER DELETE
                AS
                BEGIN
                    SET NOCOUNT ON;
                    
                    -- Log the audit entry before deletion
                    INSERT INTO [dbo].[AuditLogs] ([Timestamp], [ApplicationUserId], [Action])
                    SELECT 
                        GETUTCDATE(),
                        d.[PatientId],
                        'Logboekinvoer verwijderd'
                    FROM deleted d;
                END
            ");

            // Trigger voor PainIndication INSERT (pijnindicatie registreren)
            migrationBuilder.Sql(@"
                CREATE TRIGGER [dbo].[TR_PainIndication_Insert_Audit]
                ON [dbo].[PainIndications]
                AFTER INSERT
                AS
                BEGIN
                    SET NOCOUNT ON;
                    
                    -- Log the audit entry
                    INSERT INTO [dbo].[AuditLogs] ([Timestamp], [ApplicationUserId], [Action])
                    SELECT 
                        GETUTCDATE(),
                        i.[PatientId],
                        'Pijnindicatie geregistreerd: niveau ' + CAST(i.[PainLevel] AS NVARCHAR(MAX))
                    FROM inserted i;
                END
            ");

            // Trigger voor PainIndication UPDATE (pijnindicatie bijwerken)
            migrationBuilder.Sql(@"
                CREATE TRIGGER [dbo].[TR_PainIndication_Update_Audit]
                ON [dbo].[PainIndications]
                AFTER UPDATE
                AS
                BEGIN
                    SET NOCOUNT ON;
                    
                    -- Log the audit entry
                    INSERT INTO [dbo].[AuditLogs] ([Timestamp], [ApplicationUserId], [Action])
                    SELECT 
                        GETUTCDATE(),
                        u.[PatientId],
                        'Pijnindicatie bijgewerkt: van niveau ' + CAST(d.[PainLevel] AS NVARCHAR(MAX)) + ' naar ' + CAST(u.[PainLevel] AS NVARCHAR(MAX))
                    FROM inserted u
                    INNER JOIN deleted d ON u.[Id] = d.[Id];
                END
            ");

            // Trigger voor PainIndication DELETE (pijnindicatie verwijderen)
            migrationBuilder.Sql(@"
                CREATE TRIGGER [dbo].[TR_PainIndication_Delete_Audit]
                ON [dbo].[PainIndications]
                AFTER DELETE
                AS
                BEGIN
                    SET NOCOUNT ON;
                    
                    -- Log the audit entry before deletion
                    INSERT INTO [dbo].[AuditLogs] ([Timestamp], [ApplicationUserId], [Action])
                    SELECT 
                        GETUTCDATE(),
                        d.[PatientId],
                        'Pijnindicatie verwijderd: niveau ' + CAST(d.[PainLevel] AS NVARCHAR(MAX))
                    FROM deleted d;
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP TRIGGER [dbo].[TR_FinishedExercise_Insert_Audit];");
            migrationBuilder.Sql("DROP TRIGGER [dbo].[TR_FinishedExercise_Update_Audit];");
            migrationBuilder.Sql("DROP TRIGGER [dbo].[TR_FinishedExercise_Delete_Audit];");
            migrationBuilder.Sql("DROP TRIGGER [dbo].[TR_Note_Insert_Audit];");
            migrationBuilder.Sql("DROP TRIGGER [dbo].[TR_Note_Update_Audit];");
            migrationBuilder.Sql("DROP TRIGGER [dbo].[TR_Note_Delete_Audit];");
            migrationBuilder.Sql("DROP TRIGGER [dbo].[TR_PainIndication_Insert_Audit];");
            migrationBuilder.Sql("DROP TRIGGER [dbo].[TR_PainIndication_Update_Audit];");
            migrationBuilder.Sql("DROP TRIGGER [dbo].[TR_PainIndication_Delete_Audit];");
        }
    }
}
