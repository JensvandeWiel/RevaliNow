create table Notes
(
    Id        int identity,
    PatientId nvarchar(450) not null,
    CreatedAt datetime2     not null,
    Content   nvarchar(500) not null
);

create index IX_Notes_PatientId
    on Notes (PatientId);

alter table Notes
    add constraint PK_Notes
        primary key (Id);

alter table Notes
    add constraint FK_Notes_AspNetUsers_PatientId
        foreign key (PatientId) references AspNetUsers
            on delete cascade;

alter table Notes
    add constraint CK_Note_Content_NotEmpty
        check (len([Content]) > 0);

alter table Notes
    add constraint CK_PatientHasPatientRole2
        check ([dbo].[fnIsUserInRole]([PatientId], 'Patient') = 1);

