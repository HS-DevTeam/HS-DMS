using System;
using System.Net.Http;
using System.Threading.Tasks;
using FluentAssertions;
using Xunit;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using DMS.Api;
using System.IO;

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

        var response = await client.PostAsync("/api/documents/validate", new MultipartFormDataContent());

        response.StatusCode.Should().Be(System.Net.HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ValidateEndpoint_Returns_Ok_For_SamplePdf()
    {
        var client = _factory.CreateClient();

        var content = new MultipartFormDataContent();
        var testFilePath = Path.Combine(AppContext.BaseDirectory, "test_sample.png");
        var fileBytes = File.ReadAllBytes(testFilePath);
        var fileContent = new ByteArrayContent(fileBytes);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        content.Add(fileContent, "File", "test_sample.png");
        content.Add(new StringContent(Guid.NewGuid().ToString()), "TenantId");
        content.Add(new StringContent(Guid.NewGuid().ToString()), "ExpectedDocumentTypeId");

        var response = await client.PostAsync("/api/documents/validate", content);

        response.EnsureSuccessStatusCode();

        var resp = await response.Content.ReadFromJsonAsync<object>();
        resp.Should().NotBeNull();
    }
}
