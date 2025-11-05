create table FinishedExercises
(
    Id                       int identity,
    ExercisePlanId           int       not null,
    CompletionDate           datetime2 not null,
    CompletedFrequencyPerDay bigint    not null
);

create index IX_FinishedExercises_ExercisePlanId
    on FinishedExercises (ExercisePlanId);

alter table FinishedExercises
    add constraint PK_FinishedExercises
        primary key (Id);

alter table FinishedExercises
    add constraint FK_FinishedExercises_ExercisePlans_ExercisePlanId
        foreign key (ExercisePlanId) references ExercisePlans
            on delete cascade;

alter table FinishedExercises
    add constraint CK_CompletedFrequencyPerDay_NotExceedPlanned
        check ([dbo].[fnIsCompletedFrequencyValid]([ExercisePlanId], [CompletedFrequencyPerDay]) = 1);

alter table FinishedExercises
    add constraint CK_CompletedFrequencyPerDay_Positive
        check ([CompletedFrequencyPerDay] > 0);

