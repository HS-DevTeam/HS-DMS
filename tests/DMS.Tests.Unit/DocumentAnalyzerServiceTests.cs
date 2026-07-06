using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using Xunit;
using DMS.Application.Services;
using DMS.Application.Contracts;
using DMS.Domain.Entities;
using DMS.Application.Results;

namespace DMS.Tests.Unit;

public class DocumentAnalyzerServiceTests
{
    [Fact]
    public async Task AnalyzeAsync_Returns_highest_confidence_and_matched_keywords()
    {
        var repo = new Mock<IDocumentTypeRepository>();
        var tenantId = Guid.NewGuid();

        var dt1 = new DocumentType
        {
            Id = Guid.NewGuid(),
            Name = "Invoice",
            Keywords = new List<DocumentKeyword>
            {
                new DocumentKeyword { Value = "invoice" },
                new DocumentKeyword { Value = "total" }
            }
        };

        var dt2 = new DocumentType
        {
            Id = Guid.NewGuid(),
            Name = "Receipt",
            Keywords = new List<DocumentKeyword>
            {
                new DocumentKeyword { Value = "receipt" }
            }
        };

        repo.Setup(r => r.GetAvailableTypesAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<DocumentType> { dt1, dt2 });

        var service = new DocumentAnalyzerService(repo.Object);

        var input = new DocumentReaderResult(
            "This is an invoice with the total amount",
            new Dictionary<string, string>());

        var analysis = await service.AnalyzeAsync(tenantId, input, CancellationToken.None);

        analysis.DocumentTypeId.Should().Be(dt1.Id);
        analysis.Confidence.Should().Be(1.0m);
        analysis.MatchedKeywords.Should().Contain(new[] { "invoice", "total" });
    }

    [Fact]
    public async Task AnalyzeAsync_No_matches_returns_zero_confidence()
    {
        var repo = new Mock<IDocumentTypeRepository>();
        var tenantId = Guid.NewGuid();

        var dt = new DocumentType
        {
            Id = Guid.NewGuid(),
            Name = "Invoice",
            Keywords = new List<DocumentKeyword>
            {
                new DocumentKeyword { Value = "invoice" }
            }
        };

        repo.Setup(r => r.GetAvailableTypesAsync(tenantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<DocumentType> { dt });

        var service = new DocumentAnalyzerService(repo.Object);

        var input = new DocumentReaderResult("No relevant words here", new Dictionary<string, string>());

        var analysis = await service.AnalyzeAsync(tenantId, input, CancellationToken.None);

        analysis.Confidence.Should().Be(0m);
        analysis.MatchedKeywords.Should().BeEmpty();
    }
}
