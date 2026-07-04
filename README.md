# IK.Web

Blazor Server application for the HR Personnel Registry and Leave Module.

## Current Phase
Phase 1 implements the EF Core and MSSQL-backed domain foundation for:

- personnel and department hierarchy
- regional manager or higher manager checks
- leave types
- leave type carry-over rules and maximum accrual thresholds
- yearly leave balances
- previous-year carry-over
- 50-day carry-over warning with confirmation
- leave requests
- manager approval followed by Human Resources final approval
- audit logs
- focused service tests for the locked Phase 1 business rules

LDAP / Active Directory login and AD group role mapping are Phase 2 decisions and are not implemented in Phase 1.
The local Phase 1 login page uses static credentials, and each static login user must reference an existing `Employees.EmployeeId`.
Authenticated application pages require `AuthLevel >= 1`.
The bundled static users are linked to employee ID `1` so bootstrap can be completed in-app and the authorized `admin` user can sign in immediately after the first employee is created.
On a clean database, `/Departments` stays open until the first department is created and `/Employees` stays open until the first employee is created, but that bootstrap bypass is anonymous only and does not grant access to signed-in users with insufficient auth level.
Low-auth users can still authenticate locally for Phase 1, but `PageAccessService` blocks them from authenticated pages.

## Run
Use the .NET SDK configured for the project:

```powershell
dotnet restore IKSolution.slnx
dotnet build IKSolution.slnx
dotnet run --project IK.Web.csproj
```

If `dotnet` is not on `PATH`, use the user-local SDK:

```powershell
& "$env:USERPROFILE\.dotnet\dotnet.exe" restore IKSolution.slnx
& "$env:USERPROFILE\.dotnet\dotnet.exe" build IKSolution.slnx
& "$env:USERPROFILE\.dotnet\dotnet.exe" run --project IK.Web.csproj
```

## Database
The default connection string is `ConnectionStrings:HumanResources` in `appsettings.json`.

The aligned MSSQL creation script is:

```text
Database/001_create_human_resources_schema.sql
```

## Documentation
- `Docs/phase-1-architecture.md`
- `Docs/TODO-TOIMPLEMENT-LIST.md`

## Validation

```powershell
dotnet build IKSolution.slnx
dotnet test IKSolution.slnx
```
