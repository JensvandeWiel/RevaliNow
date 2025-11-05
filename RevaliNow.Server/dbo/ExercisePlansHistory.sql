create table ExercisePlansHistory
(
    Id                   int           not null,
    PatientId            nvarchar(450) not null,
    ExerciseId           int           not null,
    RevalidationDoctorId nvarchar(450) not null,
    StartDate            datetime2     not null,
    EndDate              datetime2     not null,
    Repetitions          bigint        not null,
    Sets                 bigint        not null,
    FrequencyPerDay      bigint        not null,
    Notes                nvarchar(500),
    PeriodEnd            datetime2     not null,
    PeriodStart          datetime2     not null
);

create clustered index ix_ExercisePlansHistory
    on ExercisePlansHistory (PeriodEnd, PeriodStart);

