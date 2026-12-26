-- RegistrationLoginApp database setup (SQL Server / SQL Server Express)
-- Run this once in SQL Server Management Studio (SSMS) or sqlcmd
-- before starting the app. It creates the database and table the
-- code expects. Passwords are stored as salted PBKDF2 hashes,
-- never as plain text, so the Password column is wide.

IF DB_ID('UserRegistration') IS NULL
    CREATE DATABASE UserRegistration;
GO

USE UserRegistration;
GO

IF OBJECT_ID('dbo.tbl_users', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbl_users
    (
        UserID   INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(100) NOT NULL UNIQUE,
        Password NVARCHAR(255) NOT NULL
    );
END
GO
