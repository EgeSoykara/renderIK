# TODO / TOIMPLEMENT LIST

## Phase 1 - Locked Decisions
- [x] Remove or replace template/demo surfaces that conflict with the HR Personnel Registry and Leave Module authority. Evidence: `Components/Pages/Counter.razor`, `Components/Pages/Weather.razor`, and `Components/Tetet.razor` were removed; `Components/Pages/Home.razor` now reflects Phase 1.
- [x] Establish the EF Core data model for Employees, Departments or Regions, LeaveTypes, LeaveBalances, LeaveRequests, LeaveApprovals, and AuditLogs. Evidence: `Models/*` and `Database/HumanResourcesDbContext.cs`.
- [x] Use MSSQL-compatible schema design with explicit primary keys, required fields, lengths or precision, indexes, uniqueness constraints, foreign keys, navigation properties, delete behavior, audit fields, and attribute-based mapping. Evidence: entity attributes plus `Database/001_create_human_resources_schema.sql`.
- [x] Model personnel manager hierarchy so each employee has a required manager before leave requests can start. Evidence: `Models/Employee.cs` and `Services/LeaveRequestService.cs`.
- [x] Model regional senior management as the region manager or a higher authorized manager. Evidence: `Models/Department.cs` and `Services/ManagementAuthorizationService.cs`.
- [x] Model annual leave renewal. Evidence: `Services/LeaveBalanceService.cs`.
- [x] Model carry-over from the previous year into the current year. Evidence: `Services/LeaveBalanceService.cs`.
- [x] Enforce the 50-day accumulation check as a warning plus confirmation, not a hard cap. Evidence: `Models/DomainConstants.cs`, `Models/LeaveType.cs`, and `Services/LeaveBalanceService.cs`.
- [x] Allow confirmed carry-over or approval to continue after the 50-day warning. Evidence: `Services/LeaveBalanceService.cs`.
- [x] Model leave request status flow from employee request to manager approval and then Human Resources final approval. Evidence: `Models/LeaveRequestStatus.cs` and `Services/LeaveRequestService.cs`.
- [x] Record rejection reasons when a manager or Human Resources rejects a request. Evidence: `Services/LeaveRequestService.cs` and `Database/001_create_human_resources_schema.sql`.
- [x] Keep rejected requests from changing leave balances. Evidence: `Services/LeaveRequestService.cs`.
- [x] Update approved leave requests so balances are adjusted through one authority path. Evidence: `Services/LeaveRequestService.cs`.
- [x] Record audit entries for login, approval actions, and data updates where Phase 1 has local authority. Evidence: `Models/AuditLog.cs`, `Services/AuditLogService.cs`, `Services/LeaveBalanceService.cs`, and `Services/LeaveRequestService.cs`. Real login audit remains Phase 2 because real login is Phase 2.
- [x] Keep identity display text canonical as "KKTC Kimlik No" wherever the field appears. Evidence: `Models/DomainConstants.cs`.
- [x] Avoid magic strings by using repository-aligned enums, constants, value objects, DB-backed configuration, or documented seed data for statuses, decisions, action types, and leave rules. Evidence: `Models/LeaveRequestStatus.cs`, `Models/LeaveApprovalDecision.cs`, `Models/LeaveApproverRole.cs`, `Models/AuditActionType.cs`, and `Models/DomainConstants.cs`.
- [x] Create minimal canonical documentation for Phase 1 architecture, data model, locked decisions, and Phase 2 pending decisions. Evidence: `Docs/phase-1-architecture.md`.
- [x] Create MSSQL database creation assets through EF Core-aligned deliverables. Evidence: `Database/001_create_human_resources_schema.sql`.
- [x] Add focused validation or acceptance coverage for the Phase 1 business rules where repo patterns support it. Evidence: `Tests/PageAccessServiceTests.cs`, `Tests/StaticLoginServiceTests.cs`, and `Tests/LoginPageTests.cs`.
- [x] Run validation and documentation checks before declaring Phase 1 complete. Evidence: `dotnet build .\IKSolution.slnx` passed with 0 warnings and 0 errors; `dotnet test .\IKSolution.slnx` passed 8 tests.
- [ ] Run the post-implementation subagent review gate and reach 10/10 production-grade status before finalizing Phase 1.

## Phase 2 - Pending Decisions
- [ ] Decide LDAP / Active Directory connection method and environment configuration.
- [ ] Decide AD group to application role mapping.
- [ ] Implement real login and authorization cutover after LDAP / AD decisions are confirmed.
- [ ] Decide whether additional deployment or operator workflow documentation is required after Phase 1.
- [ ] Complete end-to-end role-restricted UI flows after authorization decisions are confirmed.
- [ ] Run the post-implementation subagent review gate and reach 10/10 production-grade status before finalizing Phase 2.

## Phase 1 Out Of Scope
- [x] Do not implement real LDAP / Active Directory login before Phase 2 decisions are confirmed.
- [x] Do not create fake AD group mappings or placeholder production authority.
- [x] Do not hard cap leave carry-over or approval at 50 days.
