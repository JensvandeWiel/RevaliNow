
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
            
;

