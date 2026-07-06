using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using DMS.Api;
using DMS.Api.DTOs;
using DMS.Domain.Entities;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace DMS.Tests.Integration;

public class SecurityAndTenancyIntegrationTests : IClassFixture<CustomWebApplicationFactory<Program>>
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public SecurityAndTenancyIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _factory.InitializeDatabase();
    }

    [Fact]
    public async Task CreateTenant_IsPublic_AndReturns_ApiKey()
    {
        var client = _factory.CreateClient();
        var request = new CreateTenantRequest { Name = "New Public Tenant" };

        var response = await client.PostAsJsonAsync("/api/tenants", request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var tenantResponse = await response.Content.ReadFromJsonAsync<CreateTenantResponse>();
        tenantResponse.Should().NotBeNull();
        tenantResponse!.Name.Should().Be("New Public Tenant");
        tenantResponse.ApiKey.Should().NotBeNullOrWhiteSpace();
        tenantResponse.Id.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetTenants_WithoutApiKey_Returns_Unauthorized()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/tenants");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetTenants_WithApiKey_Returns_OnlyAuthenticatedTenant()
    {
        var client = _factory.CreateClient();
        Tenant? seededTenant;

        using (var scope = _factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<DMS.Infrastructure.Persistence.DmsDbContext>();
            seededTenant = await dbContext.Tenants.FirstOrDefaultAsync();
        }

        seededTenant.Should().NotBeNull();
        client.DefaultRequestHeaders.Add("X-API-Key", seededTenant!.ApiKey);

        var response = await client.GetAsync("/api/tenants");

        response.EnsureSuccessStatusCode();
        var tenants = await response.Content.ReadFromJsonAsync<Tenant[]>();
        tenants.Should().NotBeNull();
        tenants!.Length.Should().Be(1);
        tenants[0].Id.Should().Be(seededTenant.Id);
    }

    [Fact]
    public async Task GetDocumentTypes_Returns_TenantSpecificAndGlobalTypes()
    {
        var client = _factory.CreateClient();
        Tenant? seededTenant;

        using (var scope = _factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<DMS.Infrastructure.Persistence.DmsDbContext>();
            seededTenant = await dbContext.Tenants.FirstOrDefaultAsync();
            
            // Add a global document type
            var globalDocType = new DocumentType
            {
                Id = Guid.NewGuid(),
                Name = "Global System Type",
                MinimumConfidence = 0.7m,
                TenantId = null
            };
            dbContext.DocumentTypes.Add(globalDocType);
            
            // Add another tenant's document type
            var otherTenant = new Tenant
            {
                Id = Guid.NewGuid(),
                Name = "Other Tenant",
                ApiKey = DMS.Application.Services.ApiKeyGenerator.Generate(),
                Active = true
            };
            dbContext.Tenants.Add(otherTenant);
            
            var otherDocType = new DocumentType
            {
                Id = Guid.NewGuid(),
                Name = "Other Tenant Type",
                MinimumConfidence = 0.9m,
                TenantId = otherTenant.Id
            };
            dbContext.DocumentTypes.Add(otherDocType);
            
            await dbContext.SaveChangesAsync();
        }

        seededTenant.Should().NotBeNull();
        client.DefaultRequestHeaders.Add("X-API-Key", seededTenant!.ApiKey);

        var response = await client.GetAsync("/api/document-types");

        response.EnsureSuccessStatusCode();
        var types = await response.Content.ReadFromJsonAsync<DocumentType[]>();
        types.Should().NotBeNull();
        
        // Should find the seeded tenant's type and the global system type, but NOT the other tenant's type
        types.Should().Contain(t => t.TenantId == seededTenant.Id);
        types.Should().Contain(t => t.TenantId == null);
        types.Should().NotContain(t => t.Name == "Other Tenant Type");
    }

    [Fact]
    public async Task CreateDocumentType_Uses_AuthenticatedTenantId()
    {
        var client = _factory.CreateClient();
        Tenant? seededTenant;

        using (var scope = _factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<DMS.Infrastructure.Persistence.DmsDbContext>();
            seededTenant = await dbContext.Tenants.FirstOrDefaultAsync();
        }

        seededTenant.Should().NotBeNull();
        client.DefaultRequestHeaders.Add("X-API-Key", seededTenant!.ApiKey);

        var request = new CreateDocumentTypeRequest
        {
            Name = "New Custom Doc Type",
            TenantId = Guid.NewGuid() // Try to spoof Tenant ID
        };

        var response = await client.PostAsJsonAsync("/api/document-types", request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var createdType = await response.Content.ReadFromJsonAsync<DocumentType>();
        createdType.Should().NotBeNull();
        createdType!.Name.Should().Be("New Custom Doc Type");
        // Must ignore spoofed TenantId and use seededTenant.Id
        createdType.TenantId.Should().Be(seededTenant.Id);
    }

    [Fact]
    public async Task UpdateTenant_WithOwnApiKey_Succeeds()
    {
        var client = _factory.CreateClient();
        Tenant? seededTenant;

        using (var scope = _factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<DMS.Infrastructure.Persistence.DmsDbContext>();
            seededTenant = await dbContext.Tenants.FirstOrDefaultAsync();
        }

        seededTenant.Should().NotBeNull();
        client.DefaultRequestHeaders.Add("X-API-Key", seededTenant!.ApiKey);

        var request = new UpdateTenantRequest
        {
            Name = "Updated Test Tenant Name",
            Active = true
        };

        var response = await client.PutAsJsonAsync($"/api/tenants/{seededTenant.Id}", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var updatedTenant = await response.Content.ReadFromJsonAsync<Tenant>();
        updatedTenant.Should().NotBeNull();
        updatedTenant!.Name.Should().Be("Updated Test Tenant Name");
    }

    [Fact]
    public async Task UpdateTenant_WithOtherTenantApiKey_ReturnsNotFound()
    {
        var client = _factory.CreateClient();
        Tenant? seededTenant;
        Tenant? otherTenant;

        using (var scope = _factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<DMS.Infrastructure.Persistence.DmsDbContext>();
            seededTenant = await dbContext.Tenants.FirstOrDefaultAsync();

            otherTenant = new Tenant
            {
                Id = Guid.NewGuid(),
                Name = "Other Tenant",
                ApiKey = DMS.Application.Services.ApiKeyGenerator.Generate(),
                Active = true
            };
            dbContext.Tenants.Add(otherTenant);
            await dbContext.SaveChangesAsync();
        }

        seededTenant.Should().NotBeNull();
        otherTenant.Should().NotBeNull();
        
        // Add other tenant's API Key
        client.DefaultRequestHeaders.Add("X-API-Key", otherTenant!.ApiKey);

        var request = new UpdateTenantRequest
        {
            Name = "Try To Update Seeded Tenant",
            Active = true
        };

        // Try to update seededTenant.Id using otherTenant's API key
        var response = await client.PutAsJsonAsync($"/api/tenants/{seededTenant!.Id}", request);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DeleteTenant_WithOtherTenantApiKey_ReturnsNotFound()
    {
        var client = _factory.CreateClient();
        Tenant? seededTenant;
        Tenant? otherTenant;

        using (var scope = _factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<DMS.Infrastructure.Persistence.DmsDbContext>();
            seededTenant = await dbContext.Tenants.FirstOrDefaultAsync();

            otherTenant = new Tenant
            {
                Id = Guid.NewGuid(),
                Name = "Other Tenant",
                ApiKey = DMS.Application.Services.ApiKeyGenerator.Generate(),
                Active = true
            };
            dbContext.Tenants.Add(otherTenant);
            await dbContext.SaveChangesAsync();
        }

        seededTenant.Should().NotBeNull();
        otherTenant.Should().NotBeNull();

        // Add other tenant's API Key
        client.DefaultRequestHeaders.Add("X-API-Key", otherTenant!.ApiKey);

        // Try to delete seededTenant.Id using otherTenant's API key
        var response = await client.DeleteAsync($"/api/tenants/{seededTenant!.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateDocumentType_WithOtherTenantApiKey_ReturnsNotFound()
    {
        var client = _factory.CreateClient();
        Tenant? seededTenant;
        Tenant? otherTenant;
        DocumentType? seededDocType;

        using (var scope = _factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<DMS.Infrastructure.Persistence.DmsDbContext>();
            seededTenant = await dbContext.Tenants.FirstOrDefaultAsync();
            seededDocType = await dbContext.DocumentTypes.FirstOrDefaultAsync(x => x.TenantId == seededTenant!.Id);

            otherTenant = new Tenant
            {
                Id = Guid.NewGuid(),
                Name = "Other Tenant",
                ApiKey = DMS.Application.Services.ApiKeyGenerator.Generate(),
                Active = true
            };
            dbContext.Tenants.Add(otherTenant);
            await dbContext.SaveChangesAsync();
        }

        seededTenant.Should().NotBeNull();
        seededDocType.Should().NotBeNull();
        otherTenant.Should().NotBeNull();

        // Use other tenant's API Key
        client.DefaultRequestHeaders.Add("X-API-Key", otherTenant!.ApiKey);

        var request = new UpdateDocumentTypeRequest
        {
            Name = "Sneaky Update"
        };

        // Try to update seededDocType using otherTenant's API key
        var response = await client.PutAsJsonAsync($"/api/document-types/{seededDocType!.Id}", request);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DeleteDocumentType_WithOtherTenantApiKey_ReturnsNotFound()
    {
        var client = _factory.CreateClient();
        Tenant? seededTenant;
        Tenant? otherTenant;
        DocumentType? seededDocType;

        using (var scope = _factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<DMS.Infrastructure.Persistence.DmsDbContext>();
            seededTenant = await dbContext.Tenants.FirstOrDefaultAsync();
            seededDocType = await dbContext.DocumentTypes.FirstOrDefaultAsync(x => x.TenantId == seededTenant!.Id);

            otherTenant = new Tenant
            {
                Id = Guid.NewGuid(),
                Name = "Other Tenant",
                ApiKey = DMS.Application.Services.ApiKeyGenerator.Generate(),
                Active = true
            };
            dbContext.Tenants.Add(otherTenant);
            await dbContext.SaveChangesAsync();
        }

        seededTenant.Should().NotBeNull();
        seededDocType.Should().NotBeNull();
        otherTenant.Should().NotBeNull();

        // Use other tenant's API Key
        client.DefaultRequestHeaders.Add("X-API-Key", otherTenant!.ApiKey);

        // Try to delete seededDocType using otherTenant's API key
        var response = await client.DeleteAsync($"/api/document-types/{seededDocType!.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task AddKeyword_WithOtherTenantApiKey_ReturnsNotFound()
    {
        var client = _factory.CreateClient();
        Tenant? seededTenant;
        Tenant? otherTenant;
        DocumentType? seededDocType;

        using (var scope = _factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<DMS.Infrastructure.Persistence.DmsDbContext>();
            seededTenant = await dbContext.Tenants.FirstOrDefaultAsync();
            seededDocType = await dbContext.DocumentTypes.FirstOrDefaultAsync(x => x.TenantId == seededTenant!.Id);

            otherTenant = new Tenant
            {
                Id = Guid.NewGuid(),
                Name = "Other Tenant",
                ApiKey = DMS.Application.Services.ApiKeyGenerator.Generate(),
                Active = true
            };
            dbContext.Tenants.Add(otherTenant);
            await dbContext.SaveChangesAsync();
        }

        seededTenant.Should().NotBeNull();
        seededDocType.Should().NotBeNull();
        otherTenant.Should().NotBeNull();

        // Use other tenant's API Key
        client.DefaultRequestHeaders.Add("X-API-Key", otherTenant!.ApiKey);

        var request = new CreateDocumentKeywordRequest
        {
            Value = "Secret"
        };

        // Try to add keyword to seededDocType using otherTenant's API key
        var response = await client.PostAsJsonAsync($"/api/document-types/{seededDocType!.Id}/keywords", request);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
