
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
            
;

