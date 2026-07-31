using Asp.Versioning;
using DMS.Api.Configs;
using DMS.Api.Middleware;
using DMS.Application.Contracts;
using DMS.Application.Services;
using DMS.Application.UseCases.Handlers.TenantStorageConfigHandlers;
using DMS.Application.UseCases.Handlers.DocumentTypeHandlers;
using DMS.Application.UseCases.Handlers.KeywordHandlers;
using DMS.Application.UseCases.Handlers.TenantHandlers;
using DMS.Infrastructure.Analysis;
using DMS.Infrastructure.Factories;
using DMS.Infrastructure.Persistence;
using DMS.Infrastructure.Readers;
using DMS.Infrastructure.Repositories;
using DMS.Infrastructure.Services;
using DMS.Infrastructure.Storage;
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
// CORS
//
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowDashboard", policy =>
    {
        policy.WithOrigins(
                "http://localhost:8080",
                "http://localhost:5173",
                "http://localhost:3000",
                "http://localhost:4173"
            )
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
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
// Storage
//
builder.Services.Configure<StorageOptions>(
    builder.Configuration.GetSection(StorageOptions.SectionName));

builder.Services.Configure<LocalStorageOptions>(
    builder.Configuration.GetSection(LocalStorageOptions.SectionName));

builder.Services.Configure<NetworkStorageOptions>(
    builder.Configuration.GetSection(NetworkStorageOptions.SectionName));

builder.Services.Configure<CloudinaryStorageOptions>(
    builder.Configuration.GetSection(CloudinaryStorageOptions.SectionName));

builder.Services.AddScoped<ITenantStorageFactory, TenantStorageFactory>();

//
// Repositories
//
builder.Services.AddScoped<
    ITenantRepository,
    TenantRepository>();

builder.Services.AddScoped<
    IDocumentTypeRepository,
    DocumentTypeRepository>();

builder.Services.AddScoped<
    IDocumentRepository,
    DocumentRepository>();

builder.Services.AddScoped<
    ITenantStorageConfigRepository,
    TenantStorageConfigRepository>();

//
// Readers
//
builder.Services.AddScoped<TextDocumentReader>();
builder.Services.AddScoped<ExcelDocumentReader>();
builder.Services.AddScoped<PdfDocumentReader>();

//
// CQRS Handlers - Tenant
//
builder.Services.AddScoped<CreateTenantHandler>();
builder.Services.AddScoped<UpdateTenantHandler>();
builder.Services.AddScoped<DeleteTenantHandler>();
builder.Services.AddScoped<GetTenantHandler>();
builder.Services.AddScoped<ListTenantsHandler>();

//
// CQRS Handlers - DocumentType
//
builder.Services.AddScoped<CreateDocumentTypeHandler>();
builder.Services.AddScoped<UpdateDocumentTypeHandler>();
builder.Services.AddScoped<DeleteDocumentTypeHandler>();
builder.Services.AddScoped<GetDocumentTypeHandler>();
builder.Services.AddScoped<ListDocumentTypesHandler>();

//
// CQRS Handlers - Keywords
//
builder.Services.AddScoped<AddKeywordHandler>();
builder.Services.AddScoped<UpdateKeywordHandler>();
builder.Services.AddScoped<RemoveKeywordHandler>();
builder.Services.AddScoped<GetKeywordsHandler>();

//
// CQRS Handlers - TenantStorageConfig
//
builder.Services.AddScoped<CreateTenantStorageConfigHandler>();
builder.Services.AddScoped<UpdateTenantStorageConfigHandler>();
builder.Services.AddScoped<DeleteTenantStorageConfigHandler>();
builder.Services.AddScoped<GetTenantStorageConfigHandler>();
builder.Services.AddScoped<GetActiveStorageConfigByTenantHandler>();
builder.Services.AddScoped<ListStorageConfigsByTenantHandler>();

var app = builder.Build();

//
// Auto-migrate database on startup
//
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DmsDbContext>();
    db.Database.Migrate();
}

//
// CORS (must be first to handle preflight before any auth middleware)
//
app.UseCors("AllowDashboard");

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