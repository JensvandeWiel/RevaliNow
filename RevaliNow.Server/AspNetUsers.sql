create table AspNetUsers
(
    Id                   nvarchar(450)                                       not null,
    UserName             nvarchar(256),
    NormalizedUserName   nvarchar(256),
    Email                nvarchar(256),
    NormalizedEmail      nvarchar(256),
    EmailConfirmed       bit                                                 not null,
    PasswordHash         nvarchar(max),
    SecurityStamp        nvarchar(max),
    ConcurrencyStamp     nvarchar(max),
    PhoneNumber          nvarchar(max),
    PhoneNumberConfirmed bit                                                 not null,
    TwoFactorEnabled     bit                                                 not null,
    LockoutEnd           datetimeoffset,
    LockoutEnabled       bit                                                 not null,
    AccessFailedCount    int                                                 not null,
    BirthDate            datetime2     default '0001-01-01T00:00:00.0000000' not null,
    FirstName            nvarchar(50)  default N''                           not null,
    HouseNumber          bigint        default CONVERT([bigint], 0)          not null,
    HouseNumberSuffix    nvarchar(10),
    LastName             nvarchar(50)  default N''                           not null,
    OldId                int           default 0                             not null,
    StreetName           nvarchar(100) default N''                           not null
);

create index EmailIndex
    on AspNetUsers (NormalizedEmail);

create unique index UserNameIndex
    on AspNetUsers (NormalizedUserName)
    where [NormalizedUserName] IS NOT NULL;

alter table AspNetUsers
    add constraint PK_AspNetUsers
        primary key (Id);

alter table AspNetUsers
    add constraint DF__AspNetUse__Birth__5CD6CB2B default '0001-01-01T00:00:00.0000000' for BirthDate;

alter table AspNetUsers
    add constraint DF__AspNetUse__First__5DCAEF64 default N'' for FirstName;

alter table AspNetUsers
    add constraint DF__AspNetUse__House__5EBF139D default CONVERT([bigint], 0) for HouseNumber;

alter table AspNetUsers
    add constraint DF__AspNetUse__LastN__5FB337D6 default N'' for LastName;

alter table AspNetUsers
    add constraint DF__AspNetUse__OldId__60A75C0F default 0 for OldId;

alter table AspNetUsers
    add constraint DF__AspNetUse__Stree__619B8048 default N'' for StreetName;

