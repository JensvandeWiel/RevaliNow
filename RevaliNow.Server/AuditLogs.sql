create table AuditLogs
(
    Id                int identity,
    Timestamp         datetime2      not null,
    ApplicationUserId nvarchar(450)  not null,
    Action            nvarchar(2000) not null
);

create index IX_AuditLogs_ApplicationUserId
    on AuditLogs (ApplicationUserId);

create index IX_AuditLogs_Timestamp
    on AuditLogs (Timestamp);

alter table AuditLogs
    add constraint PK_AuditLogs
        primary key (Id);

alter table AuditLogs
    add constraint FK_AuditLogs_AspNetUsers_ApplicationUserId
        foreign key (ApplicationUserId) references AspNetUsers
            on delete cascade;

