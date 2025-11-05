create table PatientRevalidationDoctors
(
    PatientId            nvarchar(450)                                                                        not null,
    RevalidationDoctorId nvarchar(450)                                                                        not null,
    PeriodEnd            datetime2 generated always as row end hidden   default '9999-12-31T23:59:59.9999999' not null,
    PeriodStart          datetime2 generated always as row start hidden default '0001-01-01T00:00:00.0000000' not null,
    period for system_time (PeriodStart, PeriodEnd)
)
    with (
        system_versioning = on (history_table = dbo.PatientRevalidationDoctorsHistory)
    );

create index IX_PatientRevalidationDoctors_PatientId
    on PatientRevalidationDoctors (PatientId);

create index IX_PatientRevalidationDoctors_RevalidationDoctorId
    on PatientRevalidationDoctors (RevalidationDoctorId);

alter table PatientRevalidationDoctors
    add constraint PK_PatientRevalidationDoctors
        primary key (PatientId, RevalidationDoctorId);

alter table PatientRevalidationDoctors
    add constraint FK_PatientRevalidationDoctors_AspNetUsers_PatientId
        foreign key (PatientId) references AspNetUsers
            on delete cascade;

alter table PatientRevalidationDoctors
    add constraint FK_PatientRevalidationDoctors_AspNetUsers_RevalidationDoctorId
        foreign key (RevalidationDoctorId) references AspNetUsers;

alter table PatientRevalidationDoctors
    add constraint CK_PatientAndDoctorDiffer
        check ([PatientId] <> [RevalidationDoctorId]);

alter table PatientRevalidationDoctors
    add constraint CK_PatientHasPatientRole4
        check ([dbo].[fnIsUserInRole]([PatientId], 'Patient') = 1);

alter table PatientRevalidationDoctors
    add constraint CK_RevalidationDoctorHasDoctorRole2
        check ([dbo].[fnIsUserInRole]([RevalidationDoctorId], 'RevalidationDoctor') = 1);

alter table PatientRevalidationDoctors
    add constraint DF__PatientRe__Perio__2A164134 default '9999-12-31T23:59:59.9999999' for PeriodEnd;

alter table PatientRevalidationDoctors
    add constraint DF__PatientRe__Perio__2B0A656D default '0001-01-01T00:00:00.0000000' for PeriodStart;

