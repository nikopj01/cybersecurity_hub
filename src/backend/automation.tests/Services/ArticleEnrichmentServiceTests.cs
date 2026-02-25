using System.Text.Json;
using CyberPortal.Automation.Services;
using CyberPortal.Automation.Services.Interfaces;
using CyberPortal.Automation.Services.Models;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;

namespace CyberPortal.Automation.Tests.Services;

public class ArticleEnrichmentServiceTests
{
    [Fact]
    public async Task EnrichAsync_ShouldSkipWhenInputTooShort()
    {
        var vertexClient = new Mock<IVertexAiClient>(MockBehavior.Strict);
        var budgetService = new Mock<IAiBudgetService>(MockBehavior.Strict);
        var service = new ArticleEnrichmentService(
            vertexClient.Object,
            budgetService.Object,
            Options.Create(new VertexAiOptions
            {
                Enabled = true,
                MinInputCharacters = 500,
                MaxInputCharacters = 3000
            }),
            NullLogger<ArticleEnrichmentService>.Instance);

        var result = await service.EnrichAsync(new ArticleEnrichmentRequest
        {
            SourceName = "Source",
            Title = "T",
            Url = "https://example.com",
            Description = "Short"
        }, CancellationToken.None);

        result.SkippedForInput.Should().BeTrue();
        result.Attempted.Should().BeFalse();
    }

    [Fact]
    public async Task EnrichAsync_ShouldSkipWhenBudgetReservationFails()
    {
        var vertexClient = new Mock<IVertexAiClient>(MockBehavior.Strict);
        var budgetService = new Mock<IAiBudgetService>();
        budgetService
            .Setup(x => x.TryReserveAsync(It.IsAny<DateOnly>(), It.IsAny<decimal>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var service = new ArticleEnrichmentService(
            vertexClient.Object,
            budgetService.Object,
            Options.Create(CreateEnabledOptions()),
            NullLogger<ArticleEnrichmentService>.Instance);

        var result = await service.EnrichAsync(CreateRequest(), CancellationToken.None);

        result.SkippedForBudget.Should().BeTrue();
        result.Succeeded.Should().BeFalse();
        budgetService.Verify(x => x.CommitAsync(It.IsAny<DateOnly>(), It.IsAny<decimal>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task EnrichAsync_ShouldReleaseReservationWhenAiCallFails()
    {
        var vertexClient = new Mock<IVertexAiClient>();
        vertexClient
            .Setup(x => x.GenerateAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("bad response"));

        var budgetService = new Mock<IAiBudgetService>();
        budgetService
            .Setup(x => x.TryReserveAsync(It.IsAny<DateOnly>(), It.IsAny<decimal>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var service = new ArticleEnrichmentService(
            vertexClient.Object,
            budgetService.Object,
            Options.Create(CreateEnabledOptions()),
            NullLogger<ArticleEnrichmentService>.Instance);

        var result = await service.EnrichAsync(CreateRequest(), CancellationToken.None);

        result.Attempted.Should().BeTrue();
        result.Succeeded.Should().BeFalse();
        budgetService.Verify(x => x.ReleaseAsync(It.IsAny<DateOnly>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()), Times.Once);
        budgetService.Verify(x => x.CommitAsync(It.IsAny<DateOnly>(), It.IsAny<decimal>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task EnrichAsync_ShouldPopulateSummaryAndLegacyEntitiesOnSuccess()
    {
        var vertexClient = new Mock<IVertexAiClient>();
        vertexClient
            .Setup(x => x.GenerateAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new VertexAiResponse
            {
                Summary = "Summary text",
                PromptTokens = 100,
                OutputTokens = 50,
                Entities = new ExtractedEntities
                {
                    Vendor = new[] { "Microsoft", "Microsoft" },
                    Product = new[] { "Windows" },
                    Version = new[] { "11" },
                    TechStack = new[] { "Active Directory" }
                }
            });

        var budgetService = new Mock<IAiBudgetService>();
        budgetService
            .Setup(x => x.TryReserveAsync(It.IsAny<DateOnly>(), It.IsAny<decimal>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var service = new ArticleEnrichmentService(
            vertexClient.Object,
            budgetService.Object,
            Options.Create(CreateEnabledOptions()),
            NullLogger<ArticleEnrichmentService>.Instance);

        var result = await service.EnrichAsync(CreateRequest(), CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        result.AiSummary.Should().Be("Summary text");
        result.AiEntitiesJson.Should().NotBeNullOrWhiteSpace();
        var entities = JsonSerializer.Deserialize<List<string>>(result.AiEntitiesJson!);
        entities.Should().Contain("Vendor: Microsoft");
        entities.Should().Contain("Product: Windows");
        entities.Should().Contain("Version: 11");
        entities.Should().Contain("Tech Stack: Active Directory");
        budgetService.Verify(x => x.CommitAsync(It.IsAny<DateOnly>(), It.IsAny<decimal>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    private static VertexAiOptions CreateEnabledOptions()
    {
        return new VertexAiOptions
        {
            Enabled = true,
            DailyBudgetUsd = 2m,
            InputPricePerMillionTokens = 0.3m,
            OutputPricePerMillionTokens = 2.5m,
            MaxOutputTokens = 500,
            MinInputCharacters = 20,
            MaxInputCharacters = 3000
        };
    }

    private static ArticleEnrichmentRequest CreateRequest()
    {
        return new ArticleEnrichmentRequest
        {
            SourceName = "TheHackersNews",
            Title = "Critical zero-day vulnerability exploited in the wild",
            Url = "https://example.com/article",
            Description = "Attackers are using malicious payloads and privilege escalation in enterprise environments."
        };
    }
}
