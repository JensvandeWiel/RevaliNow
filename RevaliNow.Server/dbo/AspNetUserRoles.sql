create table AspNetUserRoles
(
    UserId nvarchar(450) not null,
    RoleId nvarchar(450) not null
);

create index IX_AspNetUserRoles_RoleId
    on AspNetUserRoles (RoleId);

alter table AspNetUserRoles
    add constraint PK_AspNetUserRoles
        primary key (UserId, RoleId);

alter table AspNetUserRoles
    add constraint FK_AspNetUserRoles_AspNetRoles_RoleId
        foreign key (RoleId) references AspNetRoles
            on delete cascade;

alter table AspNetUserRoles
    add constraint FK_AspNetUserRoles_AspNetUsers_UserId
        foreign key (UserId) references AspNetUsers
            on delete cascade;

