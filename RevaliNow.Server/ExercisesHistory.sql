create table ExercisesHistory
(
    Id          int           not null,
    Name        nvarchar(255) not null,
    Description nvarchar(255) not null,
    VideoUrl    nvarchar(255) not null,
    PeriodEnd   datetime2     not null,
    PeriodStart datetime2     not null
);

create clustered index ix_ExercisesHistory
    on ExercisesHistory (PeriodEnd, PeriodStart);

