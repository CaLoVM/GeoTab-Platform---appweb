using Cortex.Mediator.Commands;
using Cortex.Mediator.DependencyInjection;
using GeoTab.FleetManagement.Platform.u202419483.Fleet.Application.Acl;
using GeoTab.FleetManagement.Platform.u202419483.Fleet.Application.QueryServices;
using GeoTab.FleetManagement.Platform.u202419483.Fleet.Application.Internal.QueryServices;
using GeoTab.FleetManagement.Platform.u202419483.Fleet.Domain.Repositories;
using GeoTab.FleetManagement.Platform.u202419483.Fleet.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Repositories;
using GeoTab.FleetManagement.Platform.u202419483.Fleet.Infrastructure.Persistence.EntityFrameworkCore.Seeding;
using GeoTab.FleetManagement.Platform.u202419483.Fleet.Interfaces.Acl;
using GeoTab.FleetManagement.Platform.u202419483.Shared.Resources.Errors;
using GeoTab.FleetManagement.Platform.u202419483.Shared.Resources;
using GeoTab.FleetManagement.Platform.u202419483.Shared.Domain.Repositories;
using GeoTab.FleetManagement.Platform.u202419483.Shared.Infrastructure.Interfaces.AspNetCore.Configuration;
using GeoTab.FleetManagement.Platform.u202419483.Shared.Infrastructure.Mediator.Cortex.Configuration;
using GeoTab.FleetManagement.Platform.u202419483.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using GeoTab.FleetManagement.Platform.u202419483.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using GeoTab.FleetManagement.Platform.u202419483.Shared.Infrastructure.Pipeline.Middleware.Extensions;
using GeoTab.FleetManagement.Platform.u202419483.Telemetry.Application.CommandServices;
using GeoTab.FleetManagement.Platform.u202419483.Telemetry.Application.Internal.CommandServices;
using GeoTab.FleetManagement.Platform.u202419483.Telemetry.Domain.Repositories;
using GeoTab.FleetManagement.Platform.u202419483.Telemetry.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.OpenApi;

using ProblemDetailsFactory = GeoTab.FleetManagement.Platform.u202419483.Shared.Interfaces.Rest.ProblemDetails.ProblemDetailsFactory;

// Application entry point: configures dependency injection, EF Core, localization, Swagger and the
// HTTP request pipeline for the GeoTab Fleet Management Platform, then applies pending database
// migrations and starts the web host.
// Author: Giancarlo Verastigue Martinez
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddControllers(options => options.Conventions.Add(new KebabCaseRouteNamingConvention()))
    .AddDataAnnotationsLocalization()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
        options.JsonSerializerOptions.Converters.Add(new DateTimeOffsetJsonConverter());
    });

// Add ProblemDetails services
builder.Services.AddProblemDetails();

// Add Database Connection

// Configure Database Context and route EF logs through the app logger pipeline.
builder.Services.AddDbContext<AppDbContext>((serviceProvider, options) =>
{
    var connectionStringTemplate = builder.Configuration.GetConnectionString("DefaultConnection");
    if (string.IsNullOrWhiteSpace(connectionStringTemplate))
        throw new InvalidOperationException("Database connection string is not set in the configuration.");

    var connectionString = Environment.ExpandEnvironmentVariables(connectionStringTemplate);
    if (string.IsNullOrWhiteSpace(connectionString))
        throw new InvalidOperationException("Database connection string is not set in the configuration.");

    options.UseMySQL(connectionString)
        .UseLoggerFactory(serviceProvider.GetRequiredService<ILoggerFactory>())
        .EnableDetailedErrors()
        .UseSeeding((context, _) => VehicleSeeder.Seed(context))
        .UseAsyncSeeding((context, _, cancellationToken) => VehicleSeeder.SeedAsync(context, cancellationToken));

    if (builder.Environment.IsDevelopment())
        options.EnableSensitiveDataLogging();
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
// No ResourcesPath: resx files are co-located with their marker class, so the manifest resource
// name (derived from the .resx file's folder) already matches the marker class's namespace.
builder.Services.AddLocalization();

// Explicitly register IStringLocalizer for ErrorMessages and Commons
builder.Services.AddSingleton<IStringLocalizer<ErrorMessages>, StringLocalizer<ErrorMessages>>();
builder.Services
    .AddSingleton<IStringLocalizer<CommonMessages>,
        StringLocalizer<CommonMessages>>(); // Corrected from Common to Commons

// Register the custom ProblemDetailsFactory
builder.Services.AddSingleton<ProblemDetailsFactory>();


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1",
        new OpenApiInfo
        {
            Title = "GeoTab.FleetManagement.Platform",
            Version = "v1",
            Description = "GeoTab FleetManagement Platform API",
            TermsOfService = new Uri("https://geotab.com/tos"),
            Contact = new OpenApiContact
            {
                Name = "GeoTab Studios",
                Email = "contact@geotab.com"
            },
            License = new OpenApiLicense
            {
                Name = "Apache 2.0",
                Url = new Uri("https://www.apache.org/licenses/LICENSE-2.0.html")
            }
        });
   
    options.EnableAnnotations();
    
});

// Dependency Injection

// Shared Bounded Context
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

//Fleet
builder.Services.AddScoped<IVehicleRepository, VehicleRepository>();
builder.Services.AddScoped<IVehicleQueryService, VehicleQueryService>();
builder.Services.AddScoped<IFleetContextFacade, FleetContextFacade>();

//Telemetry
builder.Services.AddScoped<ITelemetryReportRepository, TelemetryReportRepository>();
builder.Services.AddScoped<ITelemetryReportCommandService, TelemetryReportCommandService>();

// Add Mediator Injection Configuration
builder.Services.AddScoped(typeof(ICommandPipelineBehavior<>), typeof(LoggingCommandBehavior<>));

// Add Cortex Mediator for Event Handling
builder.Services.AddCortexMediator(
    [typeof(Program)]);


var app = builder.Build();

// Apply pending migrations on startup (safe to call even when schema is up to date)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDbContext>();
    context.Database.Migrate();
}

// Configure the HTTP request pipeline.
app.UseGlobalExceptionHandler();

var supportedCultures = new[] { "en", "es" };
var localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture(supportedCultures[0])
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures);

app.UseRequestLocalization(localizationOptions);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();