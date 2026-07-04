using Bunit;
using IK.Web.Components.Pages;
using IK.Web.Database;
using IK.Web.Models;
using IK.Web.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MudBlazor.Services;

namespace IK.Web.Tests;

public sealed class LoginPageTests : BunitContext
{
    public LoginPageTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddMudServices();
    }

    [Fact]
    public void LowAuthUser_can_log_in_without_receiving_dashboard_access()
    {
        using var dbContext = CreateDbContext();
        SeedAuthorizedEmployee(dbContext);

        Services.AddSingleton(dbContext);
        Services.AddSingleton<AuditLogService>();
        Services.AddSingleton<UserSession>();
        Services.AddSingleton<StaticLoginService>();
        Services.AddSingleton<PageAccessService>();

        var userSession = Services.GetRequiredService<UserSession>();
        var pageAccessService = Services.GetRequiredService<PageAccessService>();
        var component = Render<Login>();
        var inputs = component.FindAll("input");

        inputs[0].Change("user");
        inputs[1].Change("user123");
        component.Find("form").Submit();

        component.WaitForAssertion(() =>
        {
            Assert.Equal("user", userSession.CurrentUser?.UserName);
            Assert.False(pageAccessService.CanAccessAuthenticatedPages(userSession.CurrentUser));
            Assert.Contains("does not grant access to authenticated pages", component.Markup);
            Assert.DoesNotContain("Continue to Dashboard", component.Markup);
        });
    }

    private static HumanResourcesDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<HumanResourcesDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new HumanResourcesDbContext(options);
    }

    private static void SeedAuthorizedEmployee(HumanResourcesDbContext dbContext)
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

        dbContext.SaveChanges();
    }
}
