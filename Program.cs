using AIReviewSystem.Middleware;
using AIReviewSystem.Services.Auth;
using AIReviewSystem.Services.Repository;
using AIReviewSystem.Services.Scan;
using AIReviewSystem.Services.AI;
using AIReviewSystem.Services.Roslyn;
using AIReviewSystem.Services.SonarQube;
using AIReviewSystem.Services.Reports;
using AIReviewSystem.Services.Dashboard;
using AIReviewSystem.Settings;

using Microsoft.EntityFrameworkCore;
using AICodeAnalyzer.Data;
using AICodeAnalyzer.Middleware;
using AICodeAnalyzer.Interfaces;
using AICodeAnalyzer.Services.Scan;
using AICodeAnalyzer.Services.Security;
using AIReviewSystem.Interfaces;
using AICodeAnalyzer.Services;

var builder = WebApplication.CreateBuilder(args);

#region MVC
builder.Services.AddControllersWithViews(); // ✅ MVC enabled
#endregion
builder.Services.AddHttpContextAccessor();
#region DB Context
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));
#endregion
builder.Services.AddSession();
#region Settings
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));
builder.Services.Configure<OllamaSettings>(builder.Configuration.GetSection("OllamaSettings"));
builder.Services.Configure<SonarSettings>(builder.Configuration.GetSection("SonarSettings"));
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
#endregion

#region DI
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IRepositoryService, RepositoryService>();
builder.Services.AddScoped<IScanService, ScanService>();
builder.Services.AddScoped<ScanOrchestrator>();
builder.Services.AddScoped<GitCloneService>();
builder.Services.AddScoped<IAIService, OllamaService>();
builder.Services.AddScoped<IRoslynService, RoslynAnalyzerService>();
builder.Services.AddScoped<ISonarService, SonarService>();
builder.Services.AddScoped<ISecurityService, SecurityScannerService>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
#endregion


var app = builder.Build();

#region Pipeline

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseStaticFiles();
app.UseSession();
app.UseRouting();

app.UseMiddleware<ExceptionMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<AuditMiddleware>();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}");
app.MapControllers();
#endregion

app.Run();