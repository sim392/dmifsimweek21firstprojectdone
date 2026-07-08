using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SmartLearnApp.Data;
using SmartLearnApp.Services;

Console.WriteLine("--- Application Starting ---");

var services = new ServiceCollection();

const string connectionString =
    "Server=localhost,1433;Database=smart;User Id=sa;Password=SIM2003@0606;TrustServerCertificate=True;";

services.AddDbContext<SmartLearnDbContext>(options =>
    options.UseSqlServer(connectionString));

services.AddScoped<StudentService>();
services.AddScoped<InstructorService>();
services.AddScoped<CourseService>();
services.AddScoped<EnrollmentService>();
services.AddScoped<AnalyticsService>();
services.AddScoped<AuditService>();

var provider = services.BuildServiceProvider();

using var scope = provider.CreateScope();

try
{
    Console.WriteLine("Step 1: Checking database connection...");

    var context = scope.ServiceProvider.GetRequiredService<SmartLearnDbContext>();

    bool connected = await context.Database.CanConnectAsync();

    if (!connected)
    {
        Console.WriteLine("Database connection failed.");
        return;
    }

    Console.WriteLine("Database connected successfully.");

    Console.WriteLine("\nStep 2: Fetching System Wide Statistics...");

    var analyticsService = scope.ServiceProvider.GetRequiredService<AnalyticsService>();
    var stats = await analyticsService.GetSystemWideStatistics();

    Console.WriteLine("\n=== SYSTEM WIDE STATISTICS ===");
    Console.WriteLine(stats);

    Console.WriteLine("\nStep 3: Fetching Student Dashboard...");

    var studentService = scope.ServiceProvider.GetRequiredService<StudentService>();
    var dashboard = await studentService.GetStudentDashboard(1);

    if (dashboard == null)
    {
        Console.WriteLine("No dashboard found for Student ID 1.");
    }
    else
    {
        Console.WriteLine("Dashboard fetched successfully.");
        Console.WriteLine(dashboard);
    }

    Console.WriteLine("\nStep 4: Testing Audit Service...");

    var auditService = scope.ServiceProvider.GetRequiredService<AuditService>();

    Console.WriteLine("\nInserting valid audit records...");

    auditService.LogAction(
        action: "Login",
        category: "Authentication",
        username: "student1",
        userId: 1,
        details: "Student logged into SmartLearn.",
        ipAddress: "127.0.0.1"
    );

    auditService.LogAction(
        action: "Enroll Course",
        category: "Enrollment",
        username: "student1",
        userId: 1,
        details: "Student enrolled in Advanced C# course.",
        ipAddress: "127.0.0.1"
    );

    auditService.LogAction(
        action: "View Dashboard",
        category: "Dashboard",
        username: "student1",
        userId: 1,
        details: "Student opened the dashboard page.",
        ipAddress: "127.0.0.1"
    );

    Console.WriteLine("Valid dummy audit records inserted successfully.");

    Console.WriteLine("\nInserting invalid audit record to trigger exception...");

    auditService.LogAction(
        action: "Delete Account",
        category: "User",
        username: null!,
        userId: 1,
        details: "This record is used to test exception handling.",
        ipAddress: "127.0.0.1"
    );

    Console.WriteLine("Invalid audit test completed. Check error log above.");

    Console.WriteLine("\n=== USER ACTIVITY FOR STUDENT ID 1 ===");

    var userActivity = auditService.GetUserActivity(1);

    foreach (var log in userActivity)
    {
        Console.WriteLine("-----------------------------------");
        Console.WriteLine($"Audit ID   : {log.AuditLogId}");
        Console.WriteLine($"Time       : {log.Timestamp}");
        Console.WriteLine($"User       : {log.Username}");
        Console.WriteLine($"User ID    : {log.UserId}");
        Console.WriteLine($"Action     : {log.Action}");
        Console.WriteLine($"Category   : {log.Category}");
        Console.WriteLine($"Details    : {log.Details}");
        Console.WriteLine($"IP Address : {log.IpAddress}");
    }

    Console.WriteLine("\n=== RECENT ACTIVITY ===");

    var recentActivity = auditService.GetRecentActivity();

    foreach (var log in recentActivity)
    {
        Console.WriteLine("-----------------------------------");
        Console.WriteLine($"Time     : {log.Timestamp}");
        Console.WriteLine($"User     : {log.Username}");
        Console.WriteLine($"Action   : {log.Action}");
        Console.WriteLine($"Category : {log.Category}");
        Console.WriteLine($"Details  : {log.Details}");
    }
}
catch (Exception ex)
{
    Console.WriteLine("\n[GENERAL ERROR]: " + ex.Message);

    if (ex.InnerException != null)
    {
        Console.WriteLine("Inner Detail: " + ex.InnerException.Message);
    }
}

Console.WriteLine("\n--- Process Finished ---");