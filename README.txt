GYM MANAGEMENT SYSTEM - ASP.NET CORE MVC

This project follows the uploaded MVC Session 05 material:
- Generic Repository
- Specific Session Repository with Include(Trainer)
- Membership Index / Create / Cancel
- SelectList dropdowns
- Attachment Service (UploadAsync, Delete, GetFile)
- Session Module (Index, Details, Create, Edit, Delete)
- Calculated Session Status

REQUIREMENTS
- Visual Studio 2022 (with ASP.NET and web development workload)
- .NET 8 SDK
- SQL Server LocalDB (installed with Visual Studio)

HOW TO OPEN
1. Extract GymManagement.zip.
2. Open GymManagement.sln in Visual Studio.
3. Wait for NuGet packages to restore.
4. Check appsettings.json. The default connection uses:
   (localdb)\MSSQLLocalDB
5. Press F5.

The app creates the database automatically on first run and adds sample plans,
trainers and members. It uses EnsureCreated for a simple classroom project.
If you change the model later, delete the GymManagementDb database and run again,
or switch to EF Core migrations.

PHOTO UPLOAD
Member photos are stored in the project's Uploads/members folder.
Only the generated photo name is stored in the database.
Allowed extensions: jpg, jpeg, png. Maximum size: 5 MB.

IMPORTANT
The project targets .NET 8.0 for broad Visual Studio compatibility.
If LocalDB is not installed, change the connection string to your SQL Server instance.
