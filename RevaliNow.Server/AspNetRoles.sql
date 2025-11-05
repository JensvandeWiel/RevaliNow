create table AspNetRoles
(
    Id               nvarchar(450) not null,
    Name             nvarchar(256),
    NormalizedName   nvarchar(256),
    ConcurrencyStamp nvarchar(max)
);

create unique index RoleNameIndex
    on AspNetRoles (NormalizedName)
    where [NormalizedName] IS NOT NULL;

alter table AspNetRoles
    add constraint PK_AspNetRoles
        primary key (Id);

