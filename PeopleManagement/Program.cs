using ServiceContracts;
using Microsoft.EntityFrameworkCore;
using Entities;
using Services;
using Serilog;
using PeopleManagement.Filters.ActionFilters;
using PeopleManagement.StartupExtensions;
using PeopleManagement.Middleware;

var builder = WebApplication.CreateBuilder(args);

//logging

//builder.Host.ConfigureLogging(LoggingProvider =>
//{
//    LoggingProvider.ClearProviders();
//    LoggingProvider.AddConsole();
//    LoggingProvider.AddDebug();
//    LoggingProvider.AddEventLog();
//});

//Serilog
builder.Host.UseSerilog((HostBuilderContext context, IServiceProvider services, LoggerConfiguration loggerConfiguration) =>
{
    //Read configuration settings from built-in IConfiguration
    loggerConfiguration.ReadFrom.Configuration(context.Configuration)
    //read out current app's services and make them available to serilog
    .ReadFrom.Services(services);
});

builder.Services.ConfigureServices(builder.Configuration);

var app = builder.Build();


if (builder.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandlingMiddleware();
}
app.UseHttpLogging();

//app.Logger.LogDebug("Debug-Message");
//app.Logger.LogInformation("Information-Message");
//app.Logger.LogWarning("Warning-Message");
//app.Logger.LogError("Error-Message");
//app.Logger.LogCritical("Cirtical-Message");

if(builder.Environment.IsEnvironment("Test") == false)
    Rotativa.AspNetCore.RotativaConfiguration.Setup("wwwroot", wkhtmltopdfRelativePath: "Rotativa");

app.UseStaticFiles();
app.UseRouting();
app.MapControllers();
app.Run();