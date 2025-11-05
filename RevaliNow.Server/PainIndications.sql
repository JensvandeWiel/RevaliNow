create table PainIndications
(
    Id          int identity,
    PatientId   nvarchar(450) not null,
    CreatedAt   datetime2     not null,
    PainLevel   int           not null,
    Explanation nvarchar(250)
);

create index IX_PainIndications_CreatedAt
    on PainIndications (CreatedAt);

create index IX_PainIndications_PatientId
    on PainIndications (PatientId);

alter table PainIndications
    add constraint PK_PainIndications
        primary key (Id);

alter table PainIndications
    add constraint FK_PainIndications_AspNetUsers_PatientId
        foreign key (PatientId) references AspNetUsers
            on delete cascade;

alter table PainIndications
    add constraint CK_PainLevel_Range
        check ([PainLevel] >= 0 AND [PainLevel] <= 10);

alter table PainIndications
    add constraint CK_PatientHasPatientRole3
        check ([dbo].[fnIsUserInRole]([PatientId], 'Patient') = 1);

