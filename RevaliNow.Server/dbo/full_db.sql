IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251010182208_AddAuthTables'
)
BEGIN
    CREATE TABLE [AspNetRoles] (
        [Id] nvarchar(450) NOT NULL,
        [Name] nvarchar(256) NULL,
        [NormalizedName] nvarchar(256) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251010182208_AddAuthTables'
)
BEGIN
    CREATE TABLE [AspNetUsers] (
        [Id] nvarchar(450) NOT NULL,
        [UserName] nvarchar(256) NULL,
        [NormalizedUserName] nvarchar(256) NULL,
        [Email] nvarchar(256) NULL,
        [NormalizedEmail] nvarchar(256) NULL,
        [EmailConfirmed] bit NOT NULL,
        [PasswordHash] nvarchar(max) NULL,
        [SecurityStamp] nvarchar(max) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        [PhoneNumber] nvarchar(max) NULL,
        [PhoneNumberConfirmed] bit NOT NULL,
        [TwoFactorEnabled] bit NOT NULL,
        [LockoutEnd] datetimeoffset NULL,
        [LockoutEnabled] bit NOT NULL,
        [AccessFailedCount] int NOT NULL,
        CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251010182208_AddAuthTables'
)
BEGIN
    CREATE TABLE [AspNetRoleClaims] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251010182208_AddAuthTables'
)
BEGIN
    CREATE TABLE [AspNetUserClaims] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251010182208_AddAuthTables'
)
BEGIN
    CREATE TABLE [AspNetUserLogins] (
        [LoginProvider] nvarchar(450) NOT NULL,
        [ProviderKey] nvarchar(450) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251010182208_AddAuthTables'
)
BEGIN
    CREATE TABLE [AspNetUserRoles] (
        [UserId] nvarchar(450) NOT NULL,
        [RoleId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251010182208_AddAuthTables'
)
BEGIN
    CREATE TABLE [AspNetUserTokens] (
        [UserId] nvarchar(450) NOT NULL,
        [LoginProvider] nvarchar(450) NOT NULL,
        [Name] nvarchar(450) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251010182208_AddAuthTables'
)
BEGIN
    CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251010182208_AddAuthTables'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251010182208_AddAuthTables'
)
BEGIN
    CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251010182208_AddAuthTables'
)
BEGIN
    CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251010182208_AddAuthTables'
)
BEGIN
    CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251010182208_AddAuthTables'
)
BEGIN
    CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251010182208_AddAuthTables'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251010182208_AddAuthTables'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251010182208_AddAuthTables', N'8.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251018121409_AddUserData'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [BirthDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251018121409_AddUserData'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [FirstName] nvarchar(50) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251018121409_AddUserData'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [HouseNumber] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251018121409_AddUserData'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [HouseNumberSuffix] nvarchar(10) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251018121409_AddUserData'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [LastName] nvarchar(50) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251018121409_AddUserData'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [OldId] int NOT NULL DEFAULT 0;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251018121409_AddUserData'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [StreetName] nvarchar(100) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251018121409_AddUserData'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251018121409_AddUserData', N'8.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251025204300_AddCheckPatientRoleFunction'
)
BEGIN

                    CREATE FUNCTION [dbo].[fnIsUserInRole](@UserId NVARCHAR(450), @RoleName NVARCHAR(256))
                    RETURNS BIT
                    AS
                    BEGIN
                        DECLARE @Result BIT = 0;
                        
                        SELECT @Result = CASE 
                            WHEN EXISTS (
                                SELECT 1 
                                FROM [AspNetUserRoles] ur
                                INNER JOIN [AspNetRoles] r ON ur.[RoleId] = r.[Id]
                                WHERE ur.[UserId] = @UserId 
                                AND r.[Name] = @RoleName
                            ) THEN 1
                            ELSE 0
                        END;
                        
                        RETURN @Result;
                    END;
                
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251025204300_AddCheckPatientRoleFunction'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251025204300_AddCheckPatientRoleFunction', N'8.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251025205434_AddPainIndicationsTable'
)
BEGIN
    CREATE TABLE [PainIndications] (
        [Id] int NOT NULL IDENTITY,
        [PatientId] nvarchar(450) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [PainLevel] int NOT NULL,
        CONSTRAINT [PK_PainIndications] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_PainLevel_Range] CHECK ([PainLevel] >= 0 AND [PainLevel] <= 10),
        CONSTRAINT [CK_PatientHasPatientRole] CHECK (dbo.fnIsUserInRole([PatientId], 'Patient') = 1),
        CONSTRAINT [FK_PainIndications_AspNetUsers_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251025205434_AddPainIndicationsTable'
)
BEGIN
    CREATE INDEX [IX_PainIndications_CreatedAt] ON [PainIndications] ([CreatedAt]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251025205434_AddPainIndicationsTable'
)
BEGIN
    CREATE INDEX [IX_PainIndications_PatientId] ON [PainIndications] ([PatientId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251025205434_AddPainIndicationsTable'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251025205434_AddPainIndicationsTable', N'8.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251025211039_AddPainIndicationExplanationColumn'
)
BEGIN
    ALTER TABLE [PainIndications] ADD [Explanation] nvarchar(250) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251025211039_AddPainIndicationExplanationColumn'
)
BEGIN
    EXEC(N'ALTER TABLE [PainIndications] ADD CONSTRAINT [CK_ExplanationNotEmpty] CHECK (LEN([Explanation]) > 0)');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251025211039_AddPainIndicationExplanationColumn'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251025211039_AddPainIndicationExplanationColumn', N'8.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251028172800_AddIsValidURLFunction'
)
BEGIN

                    CREATE FUNCTION [dbo].[fnIsValidURL] (@Url NVARCHAR(MAX))
                    RETURNS INT
                    AS
                    BEGIN
                        DECLARE @Pattern NVARCHAR(MAX);
                        DECLARE @AfterProtocol NVARCHAR(MAX);
                        DECLARE @DomainPart NVARCHAR(MAX);
                        DECLARE @DomainEndPos INT;
                        DECLARE @SlashPos INT;
                        DECLARE @QuestionPos INT;
                        DECLARE @HashPos INT;
                        DECLARE @FirstDotPos INT;
                        DECLARE @LastDotPos INT;
                        DECLARE @TldPart NVARCHAR(MAX);
                        DECLARE @i INT;
                        DECLARE @char CHAR(1);
                        
                        -- Check if URL starts with http:// or https://
                        IF @Url NOT LIKE 'http://%' AND @Url NOT LIKE 'https://%'
                            RETURN 0;
                        
                        -- Extract the part after protocol
                        IF @Url LIKE 'https://%'
                            SET @AfterProtocol = SUBSTRING(@Url, 9, LEN(@Url));
                        ELSE
                            SET @AfterProtocol = SUBSTRING(@Url, 8, LEN(@Url));
                        
                        -- Find the end of domain part (before /, ?, or #)
                        SET @SlashPos = CHARINDEX('/', @AfterProtocol);
                        SET @QuestionPos = CHARINDEX('?', @AfterProtocol);
                        SET @HashPos = CHARINDEX('#', @AfterProtocol);
                        
                        SET @DomainEndPos = LEN(@AfterProtocol) + 1;
                        IF @SlashPos > 0 SET @DomainEndPos = CASE WHEN @SlashPos < @DomainEndPos THEN @SlashPos ELSE @DomainEndPos END;
                        IF @QuestionPos > 0 SET @DomainEndPos = CASE WHEN @QuestionPos < @DomainEndPos THEN @QuestionPos ELSE @DomainEndPos END;
                        IF @HashPos > 0 SET @DomainEndPos = CASE WHEN @HashPos < @DomainEndPos THEN @HashPos ELSE @DomainEndPos END;
                        
                        SET @DomainPart = SUBSTRING(@AfterProtocol, 1, @DomainEndPos - 1);
                        
                        -- Domain must contain at least one dot
                        IF CHARINDEX('.', @DomainPart) = 0
                            RETURN 0;
                        
                        -- Find first and last dot
                        SET @FirstDotPos = CHARINDEX('.', @DomainPart);
                        SET @LastDotPos = LEN(@DomainPart) - CHARINDEX('.', REVERSE(@DomainPart)) + 1;
                        
                        -- Extract TLD (part after last dot)
                        SET @TldPart = SUBSTRING(@DomainPart, @LastDotPos + 1, LEN(@DomainPart));
                        
                        -- TLD must be 1-6 characters and contain only alphanumerics
                        IF LEN(@TldPart) < 1 OR LEN(@TldPart) > 6
                            RETURN 0;
                        
                        IF @TldPart LIKE '%[^a-zA-Z0-9()]%'
                            RETURN 0;
                        
                        -- Validate allowed characters in the entire URL
                        -- Allowed: http:// https:// . - _ @ % + ~ # = ? & / () and alphanumerics
                        SET @i = 1;
                        WHILE @i <= LEN(@Url)
                        BEGIN
                            SET @char = SUBSTRING(@Url, @i, 1);
                            -- Check if character is valid: alphanumeric or one of the allowed special chars
                            IF @char NOT LIKE '[a-zA-Z0-9:/.?=&#@_%+~#().-]'
                                RETURN 0;
                            SET @i = @i + 1;
                        END;
                        
                        RETURN 1;
                    END;
                
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251028172800_AddIsValidURLFunction'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251028172800_AddIsValidURLFunction', N'8.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251028173730_AddExerciseTable'
)
BEGIN
    CREATE TABLE [Exercises] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(255) NOT NULL,
        [Description] nvarchar(255) NOT NULL,
        [VideoUrl] nvarchar(255) NOT NULL,
        CONSTRAINT [PK_Exercises] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Description_NotEmpty] CHECK (LEN([Description]) > 0),
        CONSTRAINT [CK_Name_NotEmpty] CHECK (LEN([Name]) > 0),
        CONSTRAINT [CK_VideoUrl_Valid] CHECK (dbo.fnIsValidURL([VideoUrl]) = 1)
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251028173730_AddExerciseTable'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251028173730_AddExerciseTable', N'8.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251028184552_AddExercisePlanTable'
)
BEGIN
    ALTER TABLE [PainIndications] DROP CONSTRAINT [CK_PatientHasPatientRole];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251028184552_AddExercisePlanTable'
)
BEGIN
    CREATE TABLE [ExercisePlans] (
        [Id] int NOT NULL IDENTITY,
        [PatientId] nvarchar(450) NOT NULL,
        [ExerciseId] int NOT NULL,
        [RevalidationDoctorId] nvarchar(450) NOT NULL,
        [StartDate] datetime2 NOT NULL,
        [EndDate] datetime2 NOT NULL,
        [Repetitions] bigint NOT NULL,
        [Sets] bigint NOT NULL,
        [FrequencyPerDay] bigint NOT NULL,
        [Notes] nvarchar(500) NULL,
        CONSTRAINT [PK_ExercisePlans] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_ExercisePlan_StartDate_Before_EndDate] CHECK ([StartDate] < [EndDate]),
        CONSTRAINT [CK_FrequencyPerDay_Positive] CHECK ([FrequencyPerDay] > 0),
        CONSTRAINT [CK_Notes_NotEmptyWhenNotNull] CHECK (([Notes] IS NULL) OR (LEN([Notes]) > 0)),
        CONSTRAINT [CK_PatientHasPatientRole] CHECK (dbo.fnIsUserInRole([PatientId], 'Patient') = 1),
        CONSTRAINT [CK_Repetitions_Positive] CHECK ([Repetitions] > 0),
        CONSTRAINT [CK_RevalidationDoctorAndPatientDiffer] CHECK ([RevalidationDoctorId] <> [PatientId]),
        CONSTRAINT [CK_RevalidationDoctorHasDoctorRole] CHECK (dbo.fnIsUserInRole([RevalidationDoctorId], 'RevalidationDoctor') = 1),
        CONSTRAINT [CK_Sets_Positive] CHECK ([Sets] > 0),
        CONSTRAINT [FK_ExercisePlans_AspNetUsers_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_ExercisePlans_AspNetUsers_RevalidationDoctorId] FOREIGN KEY ([RevalidationDoctorId]) REFERENCES [AspNetUsers] ([Id]),
        CONSTRAINT [FK_ExercisePlans_Exercises_ExerciseId] FOREIGN KEY ([ExerciseId]) REFERENCES [Exercises] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251028184552_AddExercisePlanTable'
)
BEGIN
    EXEC(N'ALTER TABLE [PainIndications] ADD CONSTRAINT [CK_PatientHasPatientRole1] CHECK (dbo.fnIsUserInRole([PatientId], ''Patient'') = 1)');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251028184552_AddExercisePlanTable'
)
BEGIN
    CREATE INDEX [IX_ExercisePlans_ExerciseId] ON [ExercisePlans] ([ExerciseId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251028184552_AddExercisePlanTable'
)
BEGIN
    CREATE INDEX [IX_ExercisePlans_PatientId] ON [ExercisePlans] ([PatientId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251028184552_AddExercisePlanTable'
)
BEGIN
    CREATE INDEX [IX_ExercisePlans_RevalidationDoctorId] ON [ExercisePlans] ([RevalidationDoctorId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251028184552_AddExercisePlanTable'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251028184552_AddExercisePlanTable', N'8.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251028184752_AddIsCompletedFrequencyValidFunction'
)
BEGIN

                    CREATE FUNCTION dbo.fnIsCompletedFrequencyValid(
                        @ExercisePlanId INT,
                        @CompletedFrequencyPerDay BIGINT
                    )
                    RETURNS BIT
                    AS
                    BEGIN
                        DECLARE @PlannedFrequency BIGINT;
                        SELECT @PlannedFrequency = FrequencyPerDay FROM ExercisePlans WHERE Id = @ExercisePlanId;
                        
                        IF @CompletedFrequencyPerDay <= @PlannedFrequency
                            RETURN 1;
                        RETURN 0;
                    END;
                
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251028184752_AddIsCompletedFrequencyValidFunction'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251028184752_AddIsCompletedFrequencyValidFunction', N'8.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251028191106_AddFinishedExercisesTable'
)
BEGIN
    CREATE TABLE [FinishedExercises] (
        [Id] int NOT NULL IDENTITY,
        [ExercisePlanId] int NOT NULL,
        [CompletionDate] datetime2 NOT NULL,
        [CompletedFrequencyPerDay] bigint NOT NULL,
        CONSTRAINT [PK_FinishedExercises] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_CompletedFrequencyPerDay_NotExceedPlanned] CHECK (dbo.fnIsCompletedFrequencyValid([ExercisePlanId], [CompletedFrequencyPerDay]) = 1),
        CONSTRAINT [CK_CompletedFrequencyPerDay_Positive] CHECK ([CompletedFrequencyPerDay] > 0),
        CONSTRAINT [FK_FinishedExercises_ExercisePlans_ExercisePlanId] FOREIGN KEY ([ExercisePlanId]) REFERENCES [ExercisePlans] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251028191106_AddFinishedExercisesTable'
)
BEGIN
    CREATE INDEX [IX_FinishedExercises_ExercisePlanId] ON [FinishedExercises] ([ExercisePlanId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251028191106_AddFinishedExercisesTable'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251028191106_AddFinishedExercisesTable', N'8.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251028200000_AddExercisesPerDayView'
)
BEGIN

                    CREATE VIEW vw_ExercisesPerDay AS
                    SELECT 
                        ep.Id AS ExercisePlanId,
                        ep.PatientId,
                        ep.ExerciseId,
                        e.Name,
                        e.Description,
                        e.VideoUrl,
                        ep.RevalidationDoctorId,
                        CAST(d.Date AS DATE) AS Date,
                        ep.Repetitions,
                        ep.Sets,
                        ep.FrequencyPerDay,
                        ep.Notes,
                        ep.StartDate,
                        ep.EndDate,
                        ISNULL(SUM(CASE WHEN CAST(fe.CompletionDate AS DATE) = CAST(d.Date AS DATE) THEN fe.CompletedFrequencyPerDay ELSE 0 END), 0) AS FrequencyCompletedCount,
                        CAST(CASE WHEN ISNULL(SUM(CASE WHEN CAST(fe.CompletionDate AS DATE) = CAST(d.Date AS DATE) THEN fe.CompletedFrequencyPerDay ELSE 0 END),0) >= ep.FrequencyPerDay THEN 1 ELSE 0 END AS BIT) AS IsCompleted
                    FROM ExercisePlans ep
                    INNER JOIN Exercises e ON ep.ExerciseId = e.Id
                    CROSS APPLY (
                        SELECT DATEADD(day, number, ep.StartDate) AS Date
                        FROM master.dbo.spt_values
                        WHERE type = 'P'
                        AND DATEADD(day, number, ep.StartDate) <= ep.EndDate
                    ) d
                    LEFT JOIN FinishedExercises fe ON ep.Id = fe.ExercisePlanId
                    GROUP BY
                        ep.Id,
                        ep.PatientId,
                        ep.ExerciseId,
                        e.Name,
                        e.Description,
                        e.VideoUrl,
                        ep.RevalidationDoctorId,
                        CAST(d.Date AS DATE),
                        ep.Repetitions,
                        ep.Sets,
                        ep.FrequencyPerDay,
                        ep.Notes,
                        ep.StartDate,
                        ep.EndDate
                
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251028200000_AddExercisesPerDayView'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251028200000_AddExercisesPerDayView', N'8.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251028205857_AddPatientRevalidationDoctorTable'
)
BEGIN
    CREATE TABLE [PatientRevalidationDoctors] (
        [PatientId] nvarchar(450) NOT NULL,
        [RevalidationDoctorId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_PatientRevalidationDoctors] PRIMARY KEY ([PatientId], [RevalidationDoctorId]),
        CONSTRAINT [CK_PatientAndDoctorDiffer] CHECK ([PatientId] <> [RevalidationDoctorId]),
        CONSTRAINT [CK_PatientHasPatientRole2] CHECK (dbo.fnIsUserInRole([PatientId], 'Patient') = 1),
        CONSTRAINT [CK_RevalidationDoctorHasDoctorRole1] CHECK (dbo.fnIsUserInRole([RevalidationDoctorId], 'RevalidationDoctor') = 1),
        CONSTRAINT [FK_PatientRevalidationDoctors_AspNetUsers_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_PatientRevalidationDoctors_AspNetUsers_RevalidationDoctorId] FOREIGN KEY ([RevalidationDoctorId]) REFERENCES [AspNetUsers] ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251028205857_AddPatientRevalidationDoctorTable'
)
BEGIN
    CREATE INDEX [IX_PatientRevalidationDoctors_PatientId] ON [PatientRevalidationDoctors] ([PatientId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251028205857_AddPatientRevalidationDoctorTable'
)
BEGIN
    CREATE INDEX [IX_PatientRevalidationDoctors_RevalidationDoctorId] ON [PatientRevalidationDoctors] ([RevalidationDoctorId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251028205857_AddPatientRevalidationDoctorTable'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251028205857_AddPatientRevalidationDoctorTable', N'8.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251101144909_AddAppointmentsTable'
)
BEGIN
    ALTER TABLE [PatientRevalidationDoctors] DROP CONSTRAINT [CK_PatientHasPatientRole2];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251101144909_AddAppointmentsTable'
)
BEGIN
    ALTER TABLE [PatientRevalidationDoctors] DROP CONSTRAINT [CK_RevalidationDoctorHasDoctorRole1];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251101144909_AddAppointmentsTable'
)
BEGIN
    ALTER TABLE [PainIndications] DROP CONSTRAINT [CK_PatientHasPatientRole1];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251101144909_AddAppointmentsTable'
)
BEGIN
    ALTER TABLE [ExercisePlans] DROP CONSTRAINT [CK_PatientHasPatientRole];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251101144909_AddAppointmentsTable'
)
BEGIN
    ALTER TABLE [ExercisePlans] DROP CONSTRAINT [CK_RevalidationDoctorHasDoctorRole];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251101144909_AddAppointmentsTable'
)
BEGIN
    CREATE TABLE [Appointments] (
        [Id] int NOT NULL IDENTITY,
        [Date] datetime2 NOT NULL,
        [DurationInMinutes] bigint NOT NULL,
        [AppointmentType] nvarchar(100) NOT NULL,
        [PatientId] nvarchar(450) NOT NULL,
        [RevalidationDoctorId] nvarchar(450) NOT NULL,
        [Status] nvarchar(50) NOT NULL,
        CONSTRAINT [PK_Appointments] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Appointment_AppointmentType_NotEmpty] CHECK (LEN([AppointmentType]) > 0),
        CONSTRAINT [CK_Appointment_PatientAndDoctorDiffer] CHECK ([RevalidationDoctorId] <> [PatientId]),
        CONSTRAINT [CK_PatientHasPatientRole] CHECK (dbo.fnIsUserInRole([PatientId], 'Patient') = 1),
        CONSTRAINT [CK_RevalidationDoctorHasDoctorRole] CHECK (dbo.fnIsUserInRole([RevalidationDoctorId], 'RevalidationDoctor') = 1),
        CONSTRAINT [FK_Appointments_AspNetUsers_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Appointments_AspNetUsers_RevalidationDoctorId] FOREIGN KEY ([RevalidationDoctorId]) REFERENCES [AspNetUsers] ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251101144909_AddAppointmentsTable'
)
BEGIN
    EXEC(N'ALTER TABLE [PatientRevalidationDoctors] ADD CONSTRAINT [CK_PatientHasPatientRole3] CHECK (dbo.fnIsUserInRole([PatientId], ''Patient'') = 1)');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251101144909_AddAppointmentsTable'
)
BEGIN
    EXEC(N'ALTER TABLE [PatientRevalidationDoctors] ADD CONSTRAINT [CK_RevalidationDoctorHasDoctorRole2] CHECK (dbo.fnIsUserInRole([RevalidationDoctorId], ''RevalidationDoctor'') = 1)');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251101144909_AddAppointmentsTable'
)
BEGIN
    EXEC(N'ALTER TABLE [PainIndications] ADD CONSTRAINT [CK_PatientHasPatientRole2] CHECK (dbo.fnIsUserInRole([PatientId], ''Patient'') = 1)');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251101144909_AddAppointmentsTable'
)
BEGIN
    EXEC(N'ALTER TABLE [ExercisePlans] ADD CONSTRAINT [CK_PatientHasPatientRole1] CHECK (dbo.fnIsUserInRole([PatientId], ''Patient'') = 1)');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251101144909_AddAppointmentsTable'
)
BEGIN
    EXEC(N'ALTER TABLE [ExercisePlans] ADD CONSTRAINT [CK_RevalidationDoctorHasDoctorRole1] CHECK (dbo.fnIsUserInRole([RevalidationDoctorId], ''RevalidationDoctor'') = 1)');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251101144909_AddAppointmentsTable'
)
BEGIN
    CREATE INDEX [IX_Appointments_PatientId] ON [Appointments] ([PatientId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251101144909_AddAppointmentsTable'
)
BEGIN
    CREATE INDEX [IX_Appointments_RevalidationDoctorId] ON [Appointments] ([RevalidationDoctorId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251101144909_AddAppointmentsTable'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251101144909_AddAppointmentsTable', N'8.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251101145000_AddAppointmentIsInFutureTrigger'
)
BEGIN

                    CREATE TRIGGER [dbo].[TR_Appointments_Insert_CheckDateInFuture]
                    ON [dbo].[Appointments]
                    INSTEAD OF INSERT
                    AS
                    BEGIN
                        SET NOCOUNT ON;
                        
                        -- Check if any inserted appointment has a date in the past
                        IF EXISTS (SELECT 1 FROM inserted WHERE [Date] < GETUTCDATE())
                        BEGIN
                            THROW 50001, 'Appointment date cannot be in the past', 1;
                        END
                        
                        -- If all dates are valid, insert the records
                        INSERT INTO [dbo].[Appointments] ([Date], [DurationInMinutes], [AppointmentType], [PatientId], [RevalidationDoctorId], [Status])
                        SELECT [Date], [DurationInMinutes], [AppointmentType], [PatientId], [RevalidationDoctorId], [Status]
                        FROM inserted;
                    END
                
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251101145000_AddAppointmentIsInFutureTrigger'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251101145000_AddAppointmentIsInFutureTrigger', N'8.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251101161219_MakePainExplanationOptional'
)
BEGIN
    ALTER TABLE [PainIndications] DROP CONSTRAINT [CK_ExplanationNotEmpty];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251101161219_MakePainExplanationOptional'
)
BEGIN
    DECLARE @var0 sysname;
    SELECT @var0 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[PainIndications]') AND [c].[name] = N'Explanation');
    IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [PainIndications] DROP CONSTRAINT [' + @var0 + '];');
    ALTER TABLE [PainIndications] ALTER COLUMN [Explanation] nvarchar(250) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251101161219_MakePainExplanationOptional'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251101161219_MakePainExplanationOptional', N'8.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251101192930_AddNotesTable'
)
BEGIN
    ALTER TABLE [PatientRevalidationDoctors] DROP CONSTRAINT [CK_PatientHasPatientRole3];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251101192930_AddNotesTable'
)
BEGIN
    ALTER TABLE [PainIndications] DROP CONSTRAINT [CK_PatientHasPatientRole2];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251101192930_AddNotesTable'
)
BEGIN
    CREATE TABLE [Notes] (
        [Id] int NOT NULL IDENTITY,
        [PatientId] nvarchar(450) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [Content] nvarchar(500) NOT NULL,
        CONSTRAINT [PK_Notes] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Note_Content_NotEmpty] CHECK (LEN([Content]) > 0),
        CONSTRAINT [CK_PatientHasPatientRole2] CHECK (dbo.fnIsUserInRole([PatientId], 'Patient') = 1),
        CONSTRAINT [FK_Notes_AspNetUsers_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251101192930_AddNotesTable'
)
BEGIN
    EXEC(N'ALTER TABLE [PatientRevalidationDoctors] ADD CONSTRAINT [CK_PatientHasPatientRole4] CHECK (dbo.fnIsUserInRole([PatientId], ''Patient'') = 1)');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251101192930_AddNotesTable'
)
BEGIN
    EXEC(N'ALTER TABLE [PainIndications] ADD CONSTRAINT [CK_PatientHasPatientRole3] CHECK (dbo.fnIsUserInRole([PatientId], ''Patient'') = 1)');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251101192930_AddNotesTable'
)
BEGIN
    CREATE INDEX [IX_Notes_PatientId] ON [Notes] ([PatientId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251101192930_AddNotesTable'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251101192930_AddNotesTable', N'8.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251102180443_AddAuditLogTable'
)
BEGIN
    CREATE TABLE [AuditLogs] (
        [Id] int NOT NULL IDENTITY,
        [Timestamp] datetime2 NOT NULL,
        [ApplicationUserId] nvarchar(450) NOT NULL,
        [Action] nvarchar(2000) NOT NULL,
        CONSTRAINT [PK_AuditLogs] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AuditLogs_AspNetUsers_ApplicationUserId] FOREIGN KEY ([ApplicationUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251102180443_AddAuditLogTable'
)
BEGIN
    CREATE INDEX [IX_AuditLogs_ApplicationUserId] ON [AuditLogs] ([ApplicationUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251102180443_AddAuditLogTable'
)
BEGIN
    CREATE INDEX [IX_AuditLogs_Timestamp] ON [AuditLogs] ([Timestamp]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251102180443_AddAuditLogTable'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251102180443_AddAuditLogTable', N'8.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251102180500_AddAuditTriggers'
)
BEGIN

                    CREATE TRIGGER [dbo].[TR_FinishedExercise_Insert_Audit]
                    ON [dbo].[FinishedExercises]
                    AFTER INSERT
                    AS
                    BEGIN
                        SET NOCOUNT ON;
                        
                        -- Log the audit entry
                        INSERT INTO [dbo].[AuditLogs] ([Timestamp], [ApplicationUserId], [Action])
                        SELECT 
                            GETUTCDATE(),
                            ep.[PatientId],
                            'Oefening afgevinkt op ' + CONVERT(VARCHAR(10), i.[CompletionDate], 120)
                        FROM inserted i
                        INNER JOIN [dbo].[ExercisePlans] ep ON i.[ExercisePlanId] = ep.[Id];
                    END
                
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251102180500_AddAuditTriggers'
)
BEGIN

                    CREATE TRIGGER [dbo].[TR_FinishedExercise_Update_Audit]
                    ON [dbo].[FinishedExercises]
                    AFTER UPDATE
                    AS
                    BEGIN
                        SET NOCOUNT ON;
                        
                        -- Log the audit entry
                        INSERT INTO [dbo].[AuditLogs] ([Timestamp], [ApplicationUserId], [Action])
                        SELECT 
                            GETUTCDATE(),
                            ep.[PatientId],
                            'Oefening bijgewerkt: van ' + CAST(d.[CompletedFrequencyPerDay] AS NVARCHAR(MAX)) + ' naar ' + CAST(u.[CompletedFrequencyPerDay] AS NVARCHAR(MAX))
                        FROM inserted u
                        INNER JOIN deleted d ON u.[Id] = d.[Id]
                        INNER JOIN [dbo].[ExercisePlans] ep ON u.[ExercisePlanId] = ep.[Id];
                    END
                
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251102180500_AddAuditTriggers'
)
BEGIN

                    CREATE TRIGGER [dbo].[TR_FinishedExercise_Delete_Audit]
                    ON [dbo].[FinishedExercises]
                    AFTER DELETE
                    AS
                    BEGIN
                        SET NOCOUNT ON;
                        
                        -- Log the audit entry before deletion
                        INSERT INTO [dbo].[AuditLogs] ([Timestamp], [ApplicationUserId], [Action])
                        SELECT 
                            GETUTCDATE(),
                            ep.[PatientId],
                            'Oefening teruggezet op ' + CONVERT(VARCHAR(10), d.[CompletionDate], 120)
                        FROM deleted d
                        INNER JOIN [dbo].[ExercisePlans] ep ON d.[ExercisePlanId] = ep.[Id];
                    END
                
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251102180500_AddAuditTriggers'
)
BEGIN

                    CREATE TRIGGER [dbo].[TR_Note_Insert_Audit]
                    ON [dbo].[Notes]
                    AFTER INSERT
                    AS
                    BEGIN
                        SET NOCOUNT ON;
                        
                        -- Log the audit entry
                        INSERT INTO [dbo].[AuditLogs] ([Timestamp], [ApplicationUserId], [Action])
                        SELECT 
                            GETUTCDATE(),
                            i.[PatientId],
                            'Logboekinvoer toegevoegd'
                        FROM inserted i;
                    END
                
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251102180500_AddAuditTriggers'
)
BEGIN

                    CREATE TRIGGER [dbo].[TR_Note_Update_Audit]
                    ON [dbo].[Notes]
                    AFTER UPDATE
                    AS
                    BEGIN
                        SET NOCOUNT ON;
                        
                        -- Log the audit entry
                        INSERT INTO [dbo].[AuditLogs] ([Timestamp], [ApplicationUserId], [Action])
                        SELECT 
                            GETUTCDATE(),
                            u.[PatientId],
                            'Logboekinvoer bewerkt'
                        FROM inserted u;
                    END
                
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251102180500_AddAuditTriggers'
)
BEGIN

                    CREATE TRIGGER [dbo].[TR_Note_Delete_Audit]
                    ON [dbo].[Notes]
                    AFTER DELETE
                    AS
                    BEGIN
                        SET NOCOUNT ON;
                        
                        -- Log the audit entry before deletion
                        INSERT INTO [dbo].[AuditLogs] ([Timestamp], [ApplicationUserId], [Action])
                        SELECT 
                            GETUTCDATE(),
                            d.[PatientId],
                            'Logboekinvoer verwijderd'
                        FROM deleted d;
                    END
                
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251102180500_AddAuditTriggers'
)
BEGIN

                    CREATE TRIGGER [dbo].[TR_PainIndication_Insert_Audit]
                    ON [dbo].[PainIndications]
                    AFTER INSERT
                    AS
                    BEGIN
                        SET NOCOUNT ON;
                        
                        -- Log the audit entry
                        INSERT INTO [dbo].[AuditLogs] ([Timestamp], [ApplicationUserId], [Action])
                        SELECT 
                            GETUTCDATE(),
                            i.[PatientId],
                            'Pijnindicatie geregistreerd: niveau ' + CAST(i.[PainLevel] AS NVARCHAR(MAX))
                        FROM inserted i;
                    END
                
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251102180500_AddAuditTriggers'
)
BEGIN

                    CREATE TRIGGER [dbo].[TR_PainIndication_Update_Audit]
                    ON [dbo].[PainIndications]
                    AFTER UPDATE
                    AS
                    BEGIN
                        SET NOCOUNT ON;
                        
                        -- Log the audit entry
                        INSERT INTO [dbo].[AuditLogs] ([Timestamp], [ApplicationUserId], [Action])
                        SELECT 
                            GETUTCDATE(),
                            u.[PatientId],
                            'Pijnindicatie bijgewerkt: van niveau ' + CAST(d.[PainLevel] AS NVARCHAR(MAX)) + ' naar ' + CAST(u.[PainLevel] AS NVARCHAR(MAX))
                        FROM inserted u
                        INNER JOIN deleted d ON u.[Id] = d.[Id];
                    END
                
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251102180500_AddAuditTriggers'
)
BEGIN

                    CREATE TRIGGER [dbo].[TR_PainIndication_Delete_Audit]
                    ON [dbo].[PainIndications]
                    AFTER DELETE
                    AS
                    BEGIN
                        SET NOCOUNT ON;
                        
                        -- Log the audit entry before deletion
                        INSERT INTO [dbo].[AuditLogs] ([Timestamp], [ApplicationUserId], [Action])
                        SELECT 
                            GETUTCDATE(),
                            d.[PatientId],
                            'Pijnindicatie verwijderd: niveau ' + CAST(d.[PainLevel] AS NVARCHAR(MAX))
                        FROM deleted d;
                    END
                
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251102180500_AddAuditTriggers'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251102180500_AddAuditTriggers', N'8.0.20');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251102205112_AddTemporalTables'
)
BEGIN
    ALTER TABLE [PatientRevalidationDoctors] ADD [PeriodEnd] datetime2 NOT NULL DEFAULT '9999-12-31T23:59:59.9999999';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251102205112_AddTemporalTables'
)
BEGIN
    ALTER TABLE [PatientRevalidationDoctors] ADD [PeriodStart] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251102205112_AddTemporalTables'
)
BEGIN
    ALTER TABLE [Exercises] ADD [PeriodEnd] datetime2 NOT NULL DEFAULT '9999-12-31T23:59:59.9999999';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251102205112_AddTemporalTables'
)
BEGIN
    ALTER TABLE [Exercises] ADD [PeriodStart] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251102205112_AddTemporalTables'
)
BEGIN
    ALTER TABLE [ExercisePlans] ADD [PeriodEnd] datetime2 NOT NULL DEFAULT '9999-12-31T23:59:59.9999999';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251102205112_AddTemporalTables'
)
BEGIN
    ALTER TABLE [ExercisePlans] ADD [PeriodStart] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251102205112_AddTemporalTables'
)
BEGIN
    EXEC(N'ALTER TABLE [PatientRevalidationDoctors] ADD PERIOD FOR SYSTEM_TIME ([PeriodStart], [PeriodEnd])')
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251102205112_AddTemporalTables'
)
BEGIN
    ALTER TABLE [PatientRevalidationDoctors] ALTER COLUMN [PeriodStart] ADD HIDDEN
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251102205112_AddTemporalTables'
)
BEGIN
    ALTER TABLE [PatientRevalidationDoctors] ALTER COLUMN [PeriodEnd] ADD HIDDEN
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251102205112_AddTemporalTables'
)
BEGIN
    EXEC(N'ALTER TABLE [Exercises] ADD PERIOD FOR SYSTEM_TIME ([PeriodStart], [PeriodEnd])')
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251102205112_AddTemporalTables'
)
BEGIN
    ALTER TABLE [Exercises] ALTER COLUMN [PeriodStart] ADD HIDDEN
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251102205112_AddTemporalTables'
)
BEGIN
    ALTER TABLE [Exercises] ALTER COLUMN [PeriodEnd] ADD HIDDEN
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251102205112_AddTemporalTables'
)
BEGIN
    EXEC(N'ALTER TABLE [ExercisePlans] ADD PERIOD FOR SYSTEM_TIME ([PeriodStart], [PeriodEnd])')
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251102205112_AddTemporalTables'
)
BEGIN
    ALTER TABLE [ExercisePlans] ALTER COLUMN [PeriodStart] ADD HIDDEN
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251102205112_AddTemporalTables'
)
BEGIN
    ALTER TABLE [ExercisePlans] ALTER COLUMN [PeriodEnd] ADD HIDDEN
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251102205112_AddTemporalTables'
)
BEGIN
    DECLARE @historyTableSchema sysname = SCHEMA_NAME()
    EXEC(N'ALTER TABLE [PatientRevalidationDoctors] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = [' + @historyTableSchema + '].[PatientRevalidationDoctorsHistory]))')

END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251102205112_AddTemporalTables'
)
BEGIN
    DECLARE @historyTableSchema sysname = SCHEMA_NAME()
    EXEC(N'ALTER TABLE [Exercises] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = [' + @historyTableSchema + '].[ExercisesHistory]))')

END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251102205112_AddTemporalTables'
)
BEGIN
    DECLARE @historyTableSchema sysname = SCHEMA_NAME()
    EXEC(N'ALTER TABLE [ExercisePlans] SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = [' + @historyTableSchema + '].[ExercisePlansHistory]))')

END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251102205112_AddTemporalTables'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251102205112_AddTemporalTables', N'8.0.20');
END;
GO

COMMIT;
GO

