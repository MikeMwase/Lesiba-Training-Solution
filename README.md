# Lesiba Training Solution

ASP.NET Core MVC application for the Lesiba public website and internal LMIS. Independent of Thuto Ke Matla, KRS and ScratchTech.

## Technology
- ASP.NET Core MVC / .NET 9, C# and Razor Views
- SQL Server with Entity Framework Core
- ASP.NET Core Identity for staff authentication and roles
- Bootstrap 5 responsive UI

## Implemented foundation
- Public corporate landing page and staff sign-in/sign-out
- Staff roles: System Administrator, Training Manager, Learner Administrator, Assessor, Compliance Officer, Reporting Officer
- Internal dashboard with learner, assessor, course and pending learner-document counts
- Staff-managed learner registration with duplicate identity-number protection
- Private learner-document upload, download and verification
- Initial assessor, course, course-module and audit data models

Learners do not receive accounts and cannot self-register or upload documents. Staff perform these actions.

## Local setup
1. Install Visual Studio 2022 with ASP.NET and web development workload and .NET 9 SDK.
2. Open Lesiba.TrainingSolution.csproj.
3. Create a dedicated Lesiba SQL Server database. Do not reuse another project's database.
4. Set a local connection string using user secrets:
   dotnet user-secrets init
   dotnet user-secrets set "ConnectionStrings:LesibaConnection" "Server=YOUR_SERVER;Database=LesibaTrainingSolution;Trusted_Connection=True;TrustServerCertificate=True"
5. Install EF CLI if required: dotnet tool install --global dotnet-ef
6. Create and review the migration: dotnet ef migrations add InitialLesibaSchema
7. Apply it to the intended local database: dotnet ef database update
8. Run the application.

The application does not run EF migrations automatically at startup. Review and apply migrations deliberately, especially on hosted databases.

## Deployment notes
- Configure ConnectionStrings__LesibaConnection in MonsterASP settings. Never commit production credentials.
- Configure HTTPS.
- Ensure App_Data/uploads is persistent and writable. It is outside wwwroot; files are served through authorised controller actions.
- Provision a secure first System Administrator account before staff sign-in. No default admin password is committed.
- Uploads currently allow PDF/JPG/PNG up to 10 MB. Add file-signature validation and malware scanning before production learner-document use.

## Remaining work
- Assessor and course administration screens
- Staff user administration and secure initial-admin provisioning
- Configurable qualification/programme compliance requirements and verification workflow
- Audit history UI, reports, unit tests and integration tests
- Confirm the official logo, brand palette, website content and real contact details

Programme type and course category remain separate concepts. Progress monitoring and learner self-service are outside the current scope.