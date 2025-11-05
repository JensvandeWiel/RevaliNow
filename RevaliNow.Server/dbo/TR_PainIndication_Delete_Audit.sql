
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
            
;

