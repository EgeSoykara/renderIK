using IK.Web.Database;
using IK.Web.Models;
using IK.Web.Services;
using Microsoft.EntityFrameworkCore;

namespace IK.Web.Tests;

public sealed class PageAccessServiceTests
{
    [Fact]
    public void CanAccessAuthenticatedPages_requires_auth_level_one_by_default()
    {
        using var dbContext = CreateDbContext();
        var service = new PageAccessService(dbContext);

        Assert.False(service.CanAccessAuthenticatedPages(user: null));
        Assert.False(service.CanAccessAuthenticatedPages(new StaticLoginUser("user", "pw", "User", 1, 0)));
        Assert.True(service.CanAccessAuthenticatedPages(new StaticLoginUser("admin", "pw", "Admin", 1, 1)));
    }

    [Fact]
    public async Task CanAccessDepartmentsAsync_allows_anonymous_bootstrap_only_while_departments_are_empty()
    {
        await using var dbContext = CreateDbContext();
        var service = new PageAccessService(dbContext);

        Assert.True(await service.CanAccessDepartmentsAsync(user: null));

        dbContext.Departments.Add(new Department { DepartmentId = 1, DepartmentName = "HR" });
        await dbContext.SaveChangesAsync();

        Assert.False(await service.CanAccessDepartmentsAsync(user: null));
    }

    [Fact]
    public async Task CanAccessDepartmentsAsync_denies_signed_in_low_auth_users_even_during_bootstrap()
    {
        await using var dbContext = CreateDbContext();
        var service = new PageAccessService(dbContext);
        var lowAuthUser = new StaticLoginUser("user", "pw", "User", 1, 0);

        Assert.False(await service.CanAccessDepartmentsAsync(lowAuthUser));
    }

    [Fact]
    public async Task CanAccessEmployeesAsync_allows_anonymous_bootstrap_only_while_employees_are_empty()
    {
        await using var dbContext = CreateDbContext();
        var service = new PageAccessService(dbContext);

        Assert.True(await service.CanAccessEmployeesAsync(user: null));

        dbContext.Departments.Add(new Department { DepartmentId = 1, DepartmentName = "HR" });
        dbContext.Employees.Add(new Employee
        {
            EmployeeId = 1,
            DepartmentId = 1,
            FirstName = "Ada",
            LastName = "Lovelace",
            SicilNo = "S-001",
            KktcKimlikNo = "12345678901"
        });
        await dbContext.SaveChangesAsync();

        Assert.False(await service.CanAccessEmployeesAsync(user: null));
    }

    private static HumanResourcesDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<HumanResourcesDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new HumanResourcesDbContext(options);
    }
}
