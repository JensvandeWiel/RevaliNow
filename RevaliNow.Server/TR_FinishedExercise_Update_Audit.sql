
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
            
;

