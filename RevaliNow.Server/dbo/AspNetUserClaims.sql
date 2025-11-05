create table AspNetUserClaims
(
    Id         int identity,
    UserId     nvarchar(450) not null,
    ClaimType  nvarchar(max),
    ClaimValue nvarchar(max)
);

create index IX_AspNetUserClaims_UserId
    on AspNetUserClaims (UserId);

alter table AspNetUserClaims
    add constraint PK_AspNetUserClaims
        primary key (Id);

alter table AspNetUserClaims
    add constraint FK_AspNetUserClaims_AspNetUsers_UserId
        foreign key (UserId) references AspNetUsers
            on delete cascade;

