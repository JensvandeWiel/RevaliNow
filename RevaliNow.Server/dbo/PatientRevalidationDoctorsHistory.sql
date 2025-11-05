create table PatientRevalidationDoctorsHistory
(
    PatientId            nvarchar(450) not null,
    RevalidationDoctorId nvarchar(450) not null,
    PeriodEnd            datetime2     not null,
    PeriodStart          datetime2     not null
);

create clustered index ix_PatientRevalidationDoctorsHistory
    on PatientRevalidationDoctorsHistory (PeriodEnd, PeriodStart);

