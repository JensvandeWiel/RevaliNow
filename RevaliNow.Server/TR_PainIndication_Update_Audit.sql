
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
            
;

