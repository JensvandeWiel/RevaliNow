create table __EFMigrationsHistory
(
    MigrationId    nvarchar(150) not null,
    ProductVersion nvarchar(32)  not null
);

alter table __EFMigrationsHistory
    add constraint PK___EFMigrationsHistory
        primary key (MigrationId);

