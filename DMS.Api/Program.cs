using Asp.Versioning;
using DMS.Api.Configs;
using DMS.Api.Middleware;
using DMS.Application.Contracts;
using DMS.Application.Services;
using DMS.Infrastructure.Analysis;
using DMS.Infrastructure.Persistence;
using DMS.Infrastructure.Readers;
using DMS.Infrastructure.Repositories;
using DMS.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

//
// Controllers
//
builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter());
    });

//
// API Versioning
//
builder.Services
    .AddApiVersioning(options =>
    {
        options.DefaultApiVersion = new ApiVersion(1, 0);
        options.AssumeDefaultVersionWhenUnspecified = true;
        options.ReportApiVersions = true;
    })
    .AddApiExplorer(options =>
    {
        options.GroupNameFormat = "'v'VVV";
        options.SubstituteApiVersionInUrl = true;
    });

//
// Swagger
//
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddTransient<
    IConfigureOptions<SwaggerGenOptions>,
    ConfigureSwaggerOptions>();

builder.Services.AddSwaggerGen(options =>
{
    var xmlFile =
        $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";

    var xmlPath =
        Path.Combine(AppContext.BaseDirectory, xmlFile);

    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath, true);
    }
});

//
// Database - SQL Server
//
// builder.Services.AddDbContext<DmsDbContext>(options =>
// {
//     options.UseSqlServer(
//         builder.Configuration.GetConnectionString("CloudConnection"),
//         sqlOptions =>
//         {
//             sqlOptions.EnableRetryOnFailure(
//                 maxRetryCount: 5,
//                 maxRetryDelay: TimeSpan.FromSeconds(30),
//                 errorNumbersToAdd: null);
//         });
// });

//
// Database - SQLite
//
builder.Services.AddDbContext<DmsDbContext>(options =>
{
    options.UseSqlite(
        builder.Configuration.GetConnectionString("sqliteConnection"),
        builder => builder.MigrationsAssembly("DMS.Infrastructure")
    )
    .EnableThreadSafetyChecks(true)
    .EnableServiceProviderCaching(true)
    .UseLoggerFactory(
        LoggerFactory.Create(builder =>
        {
            builder.AddConsole();
        })
    );
});

// PostgreSQL
//
//


//
// Application Services
//
builder.Services.AddScoped<
    IDocumentValidationService,
    DocumentValidationService>();

builder.Services.AddScoped<
    IDocumentProcessingPipeline,
    DocumentProcessingPipeline>();

builder.Services.AddScoped<
    IDocumentAnalyzer,
    RuleBasedDocumentAnalyzer>();

builder.Services.AddScoped<
    IDocumentReader,
    CompositeDocumentReader>();

//
// OCR
//
builder.Services.AddScoped<
    IOcrService,
    TesseractCliOcrService>();

//
// Repositories
//
builder.Services.AddScoped<
    ITenantRepository,
    TenantRepository>();

builder.Services.AddScoped<
    IDocumentTypeRepository,
    DocumentTypeRepository>();

//
// Readers
//
builder.Services.AddScoped<TextDocumentReader>();
builder.Services.AddScoped<ExcelDocumentReader>();
builder.Services.AddScoped<PdfDocumentReader>();

var app = builder.Build();

//
// Middleware
//
app.UseMiddleware<ApiKeyAuthenticationMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    var provider = app.Services.GetRequiredService<
        Asp.Versioning.ApiExplorer.IApiVersionDescriptionProvider>();

    app.UseSwaggerUI(options =>
    {
        options.DocumentTitle = "HS-DMS API";

        foreach (var description in provider.ApiVersionDescriptions)
        {
            options.SwaggerEndpoint(
                $"/swagger/{description.GroupName}/swagger.json",
                $"HS-DMS API {description.GroupName.ToUpperInvariant()}");
        }

        options.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();