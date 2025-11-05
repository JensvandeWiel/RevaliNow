create table AspNetUserLogins
(
    LoginProvider       nvarchar(450) not null,
    ProviderKey         nvarchar(450) not null,
    ProviderDisplayName nvarchar(max),
    UserId              nvarchar(450) not null
);

create index IX_AspNetUserLogins_UserId
    on AspNetUserLogins (UserId);

alter table AspNetUserLogins
    add constraint PK_AspNetUserLogins
        primary key (LoginProvider, ProviderKey);

alter table AspNetUserLogins
    add constraint FK_AspNetUserLogins_AspNetUsers_UserId
        foreign key (UserId) references AspNetUsers
            on delete cascade;

