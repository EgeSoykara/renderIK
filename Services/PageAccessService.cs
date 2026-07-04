using IK.Web.Database;
using Microsoft.EntityFrameworkCore;

namespace IK.Web.Services;

public sealed class PageAccessService(HumanResourcesDbContext dbContext)
{
    public const int AuthenticatedPageMinimumAuthLevel = 1;

    public bool CanAccessAuthenticatedPages(
        StaticLoginUser? user,
        int minimumAuthLevel = AuthenticatedPageMinimumAuthLevel)
    {
        return user is not null && user.AuthLevel >= minimumAuthLevel;
    }

    public async Task<bool> CanAccessDepartmentsAsync(
        StaticLoginUser? user,
        CancellationToken cancellationToken = default)

    {
        int authLevel = 1;
        if (user is not null)
        {
            return CanAccessAuthenticatedPages(user, authLevel);
        }

        return !await dbContext.Departments.AnyAsync(cancellationToken);
    }

    public async Task<bool> CanAccessEmployeesAsync(
        StaticLoginUser? user,
        CancellationToken cancellationToken = default)
    {
        int authLevel = 1;
        if (user is not null)
        {
            return CanAccessAuthenticatedPages(user, authLevel);
        }

        return !await dbContext.Employees.AnyAsync(cancellationToken);
    }

        public async Task<bool> CanAccessLeaveApprovalsAsync(
        StaticLoginUser? user,
        CancellationToken cancellationToken = default)
    {
        int authLevel = 1;
        if (user is not null)
        {
            return CanAccessAuthenticatedPages(user, authLevel);
        }

        return !await dbContext.Employees.AnyAsync(cancellationToken);
    }
        public async Task<bool> CanAccessLeaveBalanceAsync(
        StaticLoginUser? user,
        CancellationToken cancellationToken = default)
    {
        int authLevel = 1;
        if (user is not null)
        {
            return CanAccessAuthenticatedPages(user, authLevel);
        }

        return !await dbContext.Employees.AnyAsync(cancellationToken);
    }
        public async Task<bool> CanAccessLeaveRequestsAsync(
        StaticLoginUser? user,
        CancellationToken cancellationToken = default)
    {
        int authLevel = 0;
        if (user is not null)
        {
            return CanAccessAuthenticatedPages(user, authLevel);
        }

        return !await dbContext.Employees.AnyAsync(cancellationToken);
    }
        public async Task<bool> CanAccessLeaveTypesAsync(
        StaticLoginUser? user,
        CancellationToken cancellationToken = default)
    {
        int authLevel = 1;
        if (user is not null)
        {
            return CanAccessAuthenticatedPages(user, authLevel);
        }

        return !await dbContext.Employees.AnyAsync(cancellationToken);
    }
        public async Task<bool> CanAccessAuditLogsAsync(
        StaticLoginUser? user,
        CancellationToken cancellationToken = default)
    {
        int authLevel = 1;
        if (user is not null)
        {
            return CanAccessAuthenticatedPages(user, authLevel);
        }

        return !await dbContext.Employees.AnyAsync(cancellationToken);
    }
}
