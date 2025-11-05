
                CREATE TRIGGER [dbo].[TR_Appointments_Insert_CheckDateInFuture]
                ON [dbo].[Appointments]
                INSTEAD OF INSERT
                AS
                BEGIN
                    SET NOCOUNT ON;
                    
                    -- Check if any inserted appointment has a date in the past
                    IF EXISTS (SELECT 1 FROM inserted WHERE [Date] < GETUTCDATE())
                    BEGIN
                        THROW 50001, 'Appointment date cannot be in the past', 1;
                    END
                    
                    -- If all dates are valid, insert the records
                    INSERT INTO [dbo].[Appointments] ([Date], [DurationInMinutes], [AppointmentType], [PatientId], [RevalidationDoctorId], [Status])
                    SELECT [Date], [DurationInMinutes], [AppointmentType], [PatientId], [RevalidationDoctorId], [Status]
                    FROM inserted;
                END
            
;

