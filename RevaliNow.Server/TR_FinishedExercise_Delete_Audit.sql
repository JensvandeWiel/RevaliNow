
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
            
;

