
using Aino.Infrastructure;
using Aino.Web.Extensions;
using Serilog;

// Init serilog
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    Log.Information("Starting web application Aino...");
    
    var builder = WebApplication.CreateBuilder(args);

    // Use serilog
    builder.Host.UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services));

    // Registry dependency injection
    builder.Services.AddInfrastructure(builder.Configuration);
    builder.Services.AddWebAuthentication(); 
    builder.Services.AddControllersWithViews();
    builder.Services.AddHealthChecks();

    var app = builder.Build();

    // Configure HTTP Request Pipeline
    app.UseSerilogRequestLogging(); // Logging all request

    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Home/Error");
        app.UseHsts();
    }

    app.UseHttpsRedirection();
    app.UseStaticFiles();

    app.UseRouting();

    app.UseAuthentication(); 
    app.UseAuthorization();

    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}");

    app.MapCustomHealthChecks();
    
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}