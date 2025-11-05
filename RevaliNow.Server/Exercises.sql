create table Exercises
(
    Id          int identity,
    Name        nvarchar(255)                                                                        not null,
    Description nvarchar(255)                                                                        not null,
    VideoUrl    nvarchar(255)                                                                        not null,
    PeriodEnd   datetime2 generated always as row end hidden   default '9999-12-31T23:59:59.9999999' not null,
    PeriodStart datetime2 generated always as row start hidden default '0001-01-01T00:00:00.0000000' not null,
    period for system_time (PeriodStart, PeriodEnd)
)
    with (
        system_versioning = on (history_table = dbo.ExercisesHistory)
    );

alter table Exercises
    add constraint PK_Exercises
        primary key (Id);

alter table Exercises
    add constraint CK_Description_NotEmpty
        check (len([Description]) > 0);

alter table Exercises
    add constraint CK_Name_NotEmpty
        check (len([Name]) > 0);

alter table Exercises
    add constraint CK_VideoUrl_Valid
        check ([dbo].[fnIsValidURL]([VideoUrl]) = 1);

alter table Exercises
    add constraint DF__Exercises__Perio__2BFE89A6 default '9999-12-31T23:59:59.9999999' for PeriodEnd;

alter table Exercises
    add constraint DF__Exercises__Perio__2CF2ADDF default '0001-01-01T00:00:00.0000000' for PeriodStart;

