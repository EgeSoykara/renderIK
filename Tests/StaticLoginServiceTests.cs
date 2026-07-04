using IK.Web.Database;
using IK.Web.Models;
using IK.Web.Services;
using Microsoft.EntityFrameworkCore;

namespace IK.Web.Tests;

public sealed class StaticLoginServiceTests
{
    [Theory]
    [InlineData("user", "user123", 0)]
    [InlineData("admin", "admin123", 1)]
    public async Task AuthenticateAsync_returns_matching_user_and_employee_for_configured_credentials(
        string userName,
        string password,
        int expectedAuthLevel)
    {
        await using var dbContext = CreateDbContext();
        await SeedAuthorizedEmployeeAsync(dbContext);
        var service = new StaticLoginService(dbContext);

        var result = await service.AuthenticateAsync(userName, password);

        Assert.True(result.CredentialsMatched);
        Assert.True(result.Succeeded);
        Assert.NotNull(result.User);
        Assert.NotNull(result.Employee);
        Assert.Equal(expectedAuthLevel, result.User!.AuthLevel);
        Assert.Equal(1, result.Employee!.EmployeeId);
    }

    [Fact]
    public async Task AuthenticateAsync_rejects_invalid_credentials()
    {
        await using var dbContext = CreateDbContext();
        await SeedAuthorizedEmployeeAsync(dbContext);
        var service = new StaticLoginService(dbContext);

        var result = await service.AuthenticateAsync("user", "wrong-password");

        Assert.False(result.CredentialsMatched);
        Assert.False(result.Succeeded);
        Assert.Null(result.User);
        Assert.Null(result.Employee);
    }

    private static HumanResourcesDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<HumanResourcesDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new HumanResourcesDbContext(options);
    }

    private static async Task SeedAuthorizedEmployeeAsync(HumanResourcesDbContext dbContext)
    {
        dbContext.Departments.Add(new Department { DepartmentId = 1, DepartmentName = "HR" });
        dbContext.Employees.Add(new Employee
        {
            EmployeeId = 1,
            DepartmentId = 1,
            FirstName = "Grace",
            LastName = "Hopper",
            SicilNo = "S-001",
            KktcKimlikNo = "12345678901"
        });

        await dbContext.SaveChangesAsync();
    }
}
