using IK.Web.Components;
using IK.Web.Database;
using IK.Web.Services;
using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddMudServices();

builder.Services.AddDbContext<HumanResourcesDbContext>(x=> x.UseSqlServer(builder.Configuration.GetConnectionString("HumanResources")));
 
builder.Services.AddScoped<UserSession>();
builder.Services.AddScoped<PageAccessService>();
builder.Services.AddScoped<StaticLoginService>();
builder.Services.AddScoped<AuditLogService>();
builder.Services.AddScoped<LeaveDayCalculator>();
builder.Services.AddScoped<LeaveBalanceService>();
builder.Services.AddScoped<LeaveRequestService>();
builder.Services.AddScoped<ManagementAuthorizationService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
