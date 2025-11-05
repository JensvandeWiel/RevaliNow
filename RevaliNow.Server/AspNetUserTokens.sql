create table AspNetUserTokens
(
    UserId        nvarchar(450) not null,
    LoginProvider nvarchar(450) not null,
    Name          nvarchar(450) not null,
    Value         nvarchar(max)
);

alter table AspNetUserTokens
    add constraint PK_AspNetUserTokens
        primary key (UserId, LoginProvider, Name);

alter table AspNetUserTokens
    add constraint FK_AspNetUserTokens_AspNetUsers_UserId
        foreign key (UserId) references AspNetUsers
            on delete cascade;

