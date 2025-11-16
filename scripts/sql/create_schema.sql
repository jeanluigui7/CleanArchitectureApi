USE ClinicDb;
GO

-- Products
IF OBJECT_ID('dbo.Products','U') IS NOT NULL DROP TABLE dbo.Products;
CREATE TABLE dbo.Products
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(120) NOT NULL,
    Description NVARCHAR(500) NULL,
    Price DECIMAL(18,2) NOT NULL DEFAULT(0),
    Stock INT NOT NULL DEFAULT(0),
    IsActive BIT NOT NULL DEFAULT(1),
    CreatedAt DATETIME2 NOT NULL DEFAULT(SYSUTCDATETIME()),
    ImageFileName NVARCHAR(260) NULL,
    ImageContentType NVARCHAR(100) NULL,
    ImageContent VARBINARY(MAX) NULL,
    ImageUrl NVARCHAR(512) NULL
);
GO

-- Patients
IF OBJECT_ID('dbo.Patients','U') IS NOT NULL DROP TABLE dbo.Patients;
CREATE TABLE dbo.Patients
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(80) NOT NULL,
    LastName NVARCHAR(120) NOT NULL,
    DocumentNumber NVARCHAR(32) NULL,
    BirthDate DATE NOT NULL,
    Phone NVARCHAR(32) NULL,
    Email NVARCHAR(256) NULL,
    IsActive BIT NOT NULL DEFAULT(1),
    CreatedAt DATETIME2 NOT NULL DEFAULT(SYSUTCDATETIME())
);
GO

-- Users / Roles / UserRoles / RefreshTokens
IF OBJECT_ID('dbo.Users','U') IS NOT NULL DROP TABLE dbo.Users;
CREATE TABLE dbo.Users
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(80) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(256) NOT NULL,
    PasswordSalt NVARCHAR(256) NOT NULL,
    Iterations INT NOT NULL DEFAULT(100000),
    Algorithm NVARCHAR(32) NOT NULL DEFAULT('PBKDF2-SHA256'),
    IsActive BIT NOT NULL DEFAULT(1),
    CreatedAt DATETIME2 NOT NULL DEFAULT(SYSUTCDATETIME())
);
GO
IF OBJECT_ID('dbo.Roles','U') IS NOT NULL DROP TABLE dbo.Roles;
CREATE TABLE dbo.Roles ( Id INT IDENTITY(1,1) PRIMARY KEY, Name NVARCHAR(80) NOT NULL UNIQUE );
GO
IF OBJECT_ID('dbo.UserRoles','U') IS NOT NULL DROP TABLE dbo.UserRoles;
CREATE TABLE dbo.UserRoles
(
    UserId INT NOT NULL, RoleId INT NOT NULL,
    PRIMARY KEY(UserId, RoleId),
    FOREIGN KEY (UserId) REFERENCES dbo.Users(Id) ON DELETE CASCADE,
    FOREIGN KEY (RoleId) REFERENCES dbo.Roles(Id) ON DELETE CASCADE
);
GO
IF OBJECT_ID('dbo.RefreshTokens','U') IS NOT NULL DROP TABLE dbo.RefreshTokens;
CREATE TABLE dbo.RefreshTokens
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    Token NVARCHAR(512) NOT NULL UNIQUE,
    ExpiresAt DATETIME2 NOT NULL,
    Revoked BIT NOT NULL DEFAULT(0),
    CreatedAt DATETIME2 NOT NULL DEFAULT(SYSUTCDATETIME()),
    FOREIGN KEY (UserId) REFERENCES dbo.Users(Id) ON DELETE CASCADE
);
GO

-- ApiAudit
IF OBJECT_ID('dbo.ApiAudit','U') IS NOT NULL DROP TABLE dbo.ApiAudit;
CREATE TABLE dbo.ApiAudit
(
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    TraceId NVARCHAR(64) NOT NULL,
    Path NVARCHAR(512) NOT NULL,
    Method NVARCHAR(16) NOT NULL,
    StatusCode INT NOT NULL,
    UserName NVARCHAR(128) NULL,
    Roles NVARCHAR(256) NULL,
    RequestBody NVARCHAR(2048) NULL,
    ResponseBody NVARCHAR(2048) NULL,
    ErrorMessage NVARCHAR(1024) NULL,
    ErrorStack NVARCHAR(MAX) NULL,
    DurationMs BIGINT NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT(SYSUTCDATETIME())
);
GO

-- Seed Roles
MERGE dbo.Roles AS T USING (VALUES ('Admin'),('Doctor'),('Nurse'),('Reception')) AS S(Name) ON T.Name=S.Name
WHEN NOT MATCHED BY TARGET THEN INSERT(Name) VALUES (S.Name);
GO

-- Patients SPs
IF OBJECT_ID('dbo.usp_Patients_Create','P') IS NOT NULL DROP PROCEDURE dbo.usp_Patients_Create; 
GO
CREATE PROCEDURE dbo.usp_Patients_Create
    @FirstName NVARCHAR(80),
    @LastName NVARCHAR(120),
    @DocumentNumber NVARCHAR(32) = NULL,
    @BirthDate DATE,
    @Phone NVARCHAR(32) = NULL,
    @Email NVARCHAR(256) = NULL,
    @IsActive BIT = 1
AS
BEGIN SET NOCOUNT ON;
    INSERT INTO dbo.Patients (FirstName, LastName, DocumentNumber, BirthDate, Phone, Email, IsActive)
    VALUES (@FirstName, @LastName, @DocumentNumber, @BirthDate, @Phone, @Email, @IsActive);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;
END
GO
IF OBJECT_ID('dbo.usp_Patients_GetById','P') IS NOT NULL DROP PROCEDURE dbo.usp_Patients_GetById;
GO
CREATE PROCEDURE dbo.usp_Patients_GetById @Id INT AS BEGIN SET NOCOUNT ON; SELECT TOP 1 * FROM dbo.Patients WHERE Id=@Id; END
GO
IF OBJECT_ID('dbo.usp_Patients_GetPaged','P') IS NOT NULL DROP PROCEDURE dbo.usp_Patients_GetPaged;
GO
CREATE PROCEDURE dbo.usp_Patients_GetPaged @Page INT=1,@PageSize INT=10,@Search NVARCHAR(120)=NULL AS
BEGIN SET NOCOUNT ON;
    DECLARE @Skip INT = (@Page-1)*@PageSize;
    SELECT * FROM dbo.Patients
    WHERE (@Search IS NULL OR FirstName LIKE '%' + @Search + '%' OR LastName LIKE '%' + @Search + '%' OR DocumentNumber LIKE '%' + @Search + '%')
    ORDER BY Id DESC OFFSET @Skip ROWS FETCH NEXT @PageSize ROWS ONLY;
END
GO
IF OBJECT_ID('dbo.usp_Patients_Update','P') IS NOT NULL DROP PROCEDURE dbo.usp_Patients_Update;
GO
CREATE PROCEDURE dbo.usp_Patients_Update @Id INT,@FirstName NVARCHAR(80),@LastName NVARCHAR(120),@DocumentNumber NVARCHAR(32)=NULL,@BirthDate DATE,@Phone NVARCHAR(32)=NULL,@Email NVARCHAR(256)=NULL,@IsActive BIT=1 AS
BEGIN SET NOCOUNT ON;
    UPDATE dbo.Patients SET FirstName=@FirstName, LastName=@LastName, DocumentNumber=@DocumentNumber, BirthDate=@BirthDate, Phone=@Phone, Email=@Email, IsActive=@IsActive WHERE Id=@Id;
    SELECT @@ROWCOUNT AS Affected;
END
GO
IF OBJECT_ID('dbo.usp_Patients_Delete','P') IS NOT NULL DROP PROCEDURE dbo.usp_Patients_Delete;
GO
CREATE PROCEDURE dbo.usp_Patients_Delete @Id INT AS BEGIN SET NOCOUNT ON; DELETE FROM dbo.Patients WHERE Id=@Id; SELECT @@ROWCOUNT AS Affected; END
GO

-- Users/Roles SPs
IF OBJECT_ID('dbo.usp_Users_Create','P') IS NOT NULL DROP PROCEDURE dbo.usp_Users_Create;
GO
CREATE PROCEDURE dbo.usp_Users_Create @Username NVARCHAR(80),@PasswordHash NVARCHAR(256),@PasswordSalt NVARCHAR(256),@Iterations INT,@Algorithm NVARCHAR(32),@IsActive BIT=1 AS
BEGIN SET NOCOUNT ON;
    INSERT INTO dbo.Users (Username, PasswordHash, PasswordSalt, Iterations, Algorithm, IsActive)
    VALUES (@Username, @PasswordHash, @PasswordSalt, @Iterations, @Algorithm, @IsActive);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;
END
GO
IF OBJECT_ID('dbo.usp_Users_GetByUsername','P') IS NOT NULL DROP PROCEDURE dbo.usp_Users_GetByUsername;
GO
CREATE PROCEDURE dbo.usp_Users_GetByUsername @Username NVARCHAR(80) AS BEGIN SET NOCOUNT ON; SELECT TOP 1 * FROM dbo.Users WHERE Username=@Username AND IsActive=1; END
GO
IF OBJECT_ID('dbo.usp_Users_GetById','P') IS NOT NULL DROP PROCEDURE dbo.usp_Users_GetById;
GO
CREATE PROCEDURE dbo.usp_Users_GetById @Id INT AS BEGIN SET NOCOUNT ON; SELECT TOP 1 * FROM dbo.Users WHERE Id=@Id AND IsActive=1; END
GO
IF OBJECT_ID('dbo.usp_UserRoles_Assign','P') IS NOT NULL DROP PROCEDURE dbo.usp_UserRoles_Assign;
GO
CREATE PROCEDURE dbo.usp_UserRoles_Assign @UserId INT, @RoleName NVARCHAR(80) AS
BEGIN SET NOCOUNT ON;
    DECLARE @RoleId INT = (SELECT TOP 1 Id FROM dbo.Roles WHERE Name=@RoleName);
    IF @RoleId IS NULL BEGIN INSERT INTO dbo.Roles(Name) VALUES (@RoleName); SET @RoleId = SCOPE_IDENTITY(); END
    IF NOT EXISTS(SELECT 1 FROM dbo.UserRoles WHERE UserId=@UserId AND RoleId=@RoleId) INSERT INTO dbo.UserRoles(UserId, RoleId) VALUES (@UserId, @RoleId);
END
GO
IF OBJECT_ID('dbo.usp_UserRoles_GetByUserId','P') IS NOT NULL DROP PROCEDURE dbo.usp_UserRoles_GetByUserId;
GO
CREATE PROCEDURE dbo.usp_UserRoles_GetByUserId @UserId INT AS BEGIN SET NOCOUNT ON; SELECT R.Name FROM dbo.UserRoles UR JOIN dbo.Roles R ON R.Id=UR.RoleId WHERE UR.UserId=@UserId; END
GO

-- Refresh tokens SPs
IF OBJECT_ID('dbo.usp_RefreshTokens_Upsert','P') IS NOT NULL DROP PROCEDURE dbo.usp_RefreshTokens_Upsert;
GO
CREATE PROCEDURE dbo.usp_RefreshTokens_Upsert @UserId INT, @Token NVARCHAR(512), @ExpiresAt DATETIME2 AS
BEGIN SET NOCOUNT ON;
    IF EXISTS(SELECT 1 FROM dbo.RefreshTokens WHERE Token=@Token)
        UPDATE dbo.RefreshTokens SET ExpiresAt=@ExpiresAt, Revoked=0 WHERE Token=@Token;
    ELSE
        INSERT INTO dbo.RefreshTokens(UserId, Token, ExpiresAt, Revoked) VALUES (@UserId, @Token, @ExpiresAt, 0);
END
GO
IF OBJECT_ID('dbo.usp_RefreshTokens_Get','P') IS NOT NULL DROP PROCEDURE dbo.usp_RefreshTokens_Get;
GO
CREATE PROCEDURE dbo.usp_RefreshTokens_Get @Token NVARCHAR(512) AS BEGIN SET NOCOUNT ON; SELECT TOP 1 UserId, ExpiresAt, Revoked FROM dbo.RefreshTokens WHERE Token=@Token; END
GO
IF OBJECT_ID('dbo.usp_RefreshTokens_Revoke','P') IS NOT NULL DROP PROCEDURE dbo.usp_RefreshTokens_Revoke;
GO
CREATE PROCEDURE dbo.usp_RefreshTokens_Revoke @Token NVARCHAR(512) AS BEGIN SET NOCOUNT ON; UPDATE dbo.RefreshTokens SET Revoked=1 WHERE Token=@Token; END
GO

-- ApiAudit SP
IF OBJECT_ID('dbo.usp_ApiAudit_Insert','P') IS NOT NULL DROP PROCEDURE dbo.usp_ApiAudit_Insert;
GO
CREATE PROCEDURE dbo.usp_ApiAudit_Insert
    @TraceId NVARCHAR(64),
    @Path NVARCHAR(512),
    @Method NVARCHAR(16),
    @StatusCode INT,
    @UserName NVARCHAR(128) = NULL,
    @Roles NVARCHAR(256) = NULL,
    @RequestBody NVARCHAR(2048) = NULL,
    @ResponseBody NVARCHAR(2048) = NULL,
    @ErrorMessage NVARCHAR(1024) = NULL,
    @ErrorStack NVARCHAR(MAX) = NULL,
    @DurationMs BIGINT
AS
BEGIN SET NOCOUNT ON;
    INSERT INTO dbo.ApiAudit (TraceId, Path, Method, StatusCode, UserName, Roles, RequestBody, ResponseBody, ErrorMessage, ErrorStack, DurationMs)
    VALUES (@TraceId, @Path, @Method, @StatusCode, @UserName, @Roles, @RequestBody, @ResponseBody, @ErrorMessage, @ErrorStack, @DurationMs);
END
GO
