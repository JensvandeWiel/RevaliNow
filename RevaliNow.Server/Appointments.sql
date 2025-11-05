create table Appointments
(
    Id                   int identity,
    Date                 datetime2     not null,
    DurationInMinutes    bigint        not null,
    AppointmentType      nvarchar(100) not null,
    PatientId            nvarchar(450) not null,
    RevalidationDoctorId nvarchar(450) not null,
    Status               nvarchar(50)  not null
);

create index IX_Appointments_PatientId
    on Appointments (PatientId);

create index IX_Appointments_RevalidationDoctorId
    on Appointments (RevalidationDoctorId);

alter table Appointments
    add constraint PK_Appointments
        primary key (Id);

alter table Appointments
    add constraint FK_Appointments_AspNetUsers_PatientId
        foreign key (PatientId) references AspNetUsers
            on delete cascade;

alter table Appointments
    add constraint FK_Appointments_AspNetUsers_RevalidationDoctorId
        foreign key (RevalidationDoctorId) references AspNetUsers;

alter table Appointments
    add constraint CK_Appointment_AppointmentType_NotEmpty
        check (len([AppointmentType]) > 0);

alter table Appointments
    add constraint CK_Appointment_PatientAndDoctorDiffer
        check ([RevalidationDoctorId] <> [PatientId]);

alter table Appointments
    add constraint CK_PatientHasPatientRole
        check ([dbo].[fnIsUserInRole]([PatientId], 'Patient') = 1);

alter table Appointments
    add constraint CK_RevalidationDoctorHasDoctorRole
        check ([dbo].[fnIsUserInRole]([RevalidationDoctorId], 'RevalidationDoctor') = 1);

