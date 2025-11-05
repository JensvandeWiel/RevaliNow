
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
            
;

