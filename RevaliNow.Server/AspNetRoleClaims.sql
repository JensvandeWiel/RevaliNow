create table AspNetRoleClaims
(
    Id         int identity,
    RoleId     nvarchar(450) not null,
    ClaimType  nvarchar(max),
    ClaimValue nvarchar(max)
);

create index IX_AspNetRoleClaims_RoleId
    on AspNetRoleClaims (RoleId);

alter table AspNetRoleClaims
    add constraint PK_AspNetRoleClaims
        primary key (Id);

alter table AspNetRoleClaims
    add constraint FK_AspNetRoleClaims_AspNetRoles_RoleId
        foreign key (RoleId) references AspNetRoles
            on delete cascade;

