using System;
using System.Net.Http;
using System.Threading.Tasks;
using FluentAssertions;
using Xunit;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using DMS.Api;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DMS.Tests.Integration;

public class DocumentValidationIntegrationTests : IClassFixture<CustomWebApplicationFactory<Program>>
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public DocumentValidationIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _factory.InitializeDatabase();
    }

    [Fact]
    public async Task ValidateEndpoint_Returns_BadRequest_When_FileMissing()
    {
        var client = _factory.CreateClient();
        
        // Get the test tenant's API key
        using (var scope = _factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<DMS.Infrastructure.Persistence.DmsDbContext>();
            var tenant = await dbContext.Tenants.FirstOrDefaultAsync();
            if (tenant != null)
            {
                client.DefaultRequestHeaders.Add("X-API-Key", tenant.ApiKey);
            }
        }

        var response = await client.PostAsync("/api/documents/validate", new MultipartFormDataContent());

        response.StatusCode.Should().Be(System.Net.HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ValidateEndpoint_Returns_Ok_For_SamplePdf()
    {
        var client = _factory.CreateClient();
        
        // Get the seeded tenant's API key from the database
        using (var scope = _factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<DMS.Infrastructure.Persistence.DmsDbContext>();
            var tenant = await dbContext.DocumentTypes.FirstOrDefaultAsync();
            var tenantRecord = await dbContext.Tenants.FirstOrDefaultAsync();
            
            if (tenantRecord != null)
            {
                client.DefaultRequestHeaders.Add("X-API-Key", tenantRecord.ApiKey);
            }
        }

        var content = new MultipartFormDataContent();
        var testFilePath = Path.Combine(AppContext.BaseDirectory, "test_sample.png");
        var fileBytes = File.ReadAllBytes(testFilePath);
        var fileContent = new ByteArrayContent(fileBytes);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        content.Add(fileContent, "File", "test_sample.png");
        
        // Get expected document type from database
        using (var scope = _factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<DMS.Infrastructure.Persistence.DmsDbContext>();
            var documentType = await dbContext.DocumentTypes.FirstOrDefaultAsync();
            if (documentType != null)
            {
                content.Add(new StringContent(documentType.Id.ToString()), "ExpectedDocumentTypeId");
            }
        }

        var response = await client.PostAsync("/api/documents/validate", content);

        response.EnsureSuccessStatusCode();

        var resp = await response.Content.ReadFromJsonAsync<object>();
        resp.Should().NotBeNull();
    }
}
