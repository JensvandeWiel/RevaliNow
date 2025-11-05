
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
            
;

