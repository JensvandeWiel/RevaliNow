create table ExercisePlans
(
    Id                   int identity,
    PatientId            nvarchar(450)                                                                        not null,
    ExerciseId           int                                                                                  not null,
    RevalidationDoctorId nvarchar(450)                                                                        not null,
    StartDate            datetime2                                                                            not null,
    EndDate              datetime2                                                                            not null,
    Repetitions          bigint                                                                               not null,
    Sets                 bigint                                                                               not null,
    FrequencyPerDay      bigint                                                                               not null,
    Notes                nvarchar(500),
    PeriodEnd            datetime2 generated always as row end hidden   default '9999-12-31T23:59:59.9999999' not null,
    PeriodStart          datetime2 generated always as row start hidden default '0001-01-01T00:00:00.0000000' not null,
    period for system_time (PeriodStart, PeriodEnd)
)
    with (
        system_versioning = on (history_table = dbo.ExercisePlansHistory)
    );

create index IX_ExercisePlans_ExerciseId
    on ExercisePlans (ExerciseId);

create index IX_ExercisePlans_PatientId
    on ExercisePlans (PatientId);

create index IX_ExercisePlans_RevalidationDoctorId
    on ExercisePlans (RevalidationDoctorId);

alter table ExercisePlans
    add constraint PK_ExercisePlans
        primary key (Id);

alter table ExercisePlans
    add constraint FK_ExercisePlans_AspNetUsers_PatientId
        foreign key (PatientId) references AspNetUsers
            on delete cascade;

alter table ExercisePlans
    add constraint FK_ExercisePlans_AspNetUsers_RevalidationDoctorId
        foreign key (RevalidationDoctorId) references AspNetUsers;

alter table ExercisePlans
    add constraint FK_ExercisePlans_Exercises_ExerciseId
        foreign key (ExerciseId) references Exercises
            on delete cascade;

alter table ExercisePlans
    add constraint CK_ExercisePlan_StartDate_Before_EndDate
        check ([StartDate] < [EndDate]);

alter table ExercisePlans
    add constraint CK_FrequencyPerDay_Positive
        check ([FrequencyPerDay] > 0);

alter table ExercisePlans
    add constraint CK_Notes_NotEmptyWhenNotNull
        check ([Notes] IS NULL OR len([Notes]) > 0);

alter table ExercisePlans
    add constraint CK_PatientHasPatientRole1
        check ([dbo].[fnIsUserInRole]([PatientId], 'Patient') = 1);

alter table ExercisePlans
    add constraint CK_Repetitions_Positive
        check ([Repetitions] > 0);

alter table ExercisePlans
    add constraint CK_RevalidationDoctorAndPatientDiffer
        check ([RevalidationDoctorId] <> [PatientId]);

alter table ExercisePlans
    add constraint CK_RevalidationDoctorHasDoctorRole1
        check ([dbo].[fnIsUserInRole]([RevalidationDoctorId], 'RevalidationDoctor') = 1);

alter table ExercisePlans
    add constraint CK_Sets_Positive
        check ([Sets] > 0);

alter table ExercisePlans
    add constraint DF__ExerciseP__Perio__2DE6D218 default '9999-12-31T23:59:59.9999999' for PeriodEnd;

alter table ExercisePlans
    add constraint DF__ExerciseP__Perio__2EDAF651 default '0001-01-01T00:00:00.0000000' for PeriodStart;

