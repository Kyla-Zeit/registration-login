# Registration and Login

A C# Windows Forms learning project with two forms: a registration form that creates an account in a local SQL Server database, and a login form that checks the username and password against that database. Use the LOGIN and REGISTER links on each form to switch between them.

**Learning project only - do not use a real password with it, and do not use this code as the basis for a real account system.** Passwords are stored as salted PBKDF2 hashes and every query is parameterized, but a production system needs far more than this: a proper identity framework, account recovery, rate limiting, and auditing, among other things.

## Setup

You need Windows, Visual Studio 2022 with the ".NET desktop development" workload, and a local SQL Server or SQL Server Express instance.

1. Run `RegistrationLoginApp/users.sql` once in SQL Server Management Studio or `sqlcmd`. It creates the `UserRegistration` database and the `tbl_users` table the code expects.
2. Check the connection string in `RegistrationLoginApp/App.config`. It points at the default local instance (`.\SQLEXPRESS`) with Windows authentication; change the data source if your instance has a different name.
3. Open `RegistrationLoginApp/RegistrationLoginApp.sln` in Visual Studio and press F5.

From a Developer PowerShell for Visual Studio, the equivalent build commands are:

```powershell
msbuild RegistrationLoginApp\RegistrationLoginApp.sln /p:Configuration=Release
.\RegistrationLoginApp\bin\Release\RegistrationLoginApp.exe
```

Registering with a username that already exists shows a message instead of creating a duplicate, and logging in with the wrong password shows "Invalid username/password". A successful login currently just shows a "Logging in..." message; there is no signed-in area behind it.

## Project layout

- `RegistrationLoginApp/Form1.cs` - the registration form.
- `RegistrationLoginApp/frmLogin.cs` - the login form.
- `RegistrationLoginApp/PasswordHasher.cs` - salted PBKDF2 password hashing and verification.
- `RegistrationLoginApp/users.sql` - database and table setup script.
- `RegistrationLoginApp/App.config` - the database connection string.
