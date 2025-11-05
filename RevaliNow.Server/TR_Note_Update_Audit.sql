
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
            
;

