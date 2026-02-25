using CyberPortal.Api.Models;
using CyberPortal.Api.Repositories.Interfaces;
using CyberPortal.Api.Services;
using FluentAssertions;
using Moq;

namespace CyberPortal.Api.Tests.Services;

public class ArticleServiceTests
{
    [Fact]
    public async Task GetPagedAsync_Should_Trim_Filters_And_Map_Items()
    {
        var repository = new Mock<IArticleRepository>();
        var article = new Article
        {
            Id = Guid.NewGuid(),
            SourceName = "CSOOnline",
            Title = "Firewall hardening guidance",
            Url = "https://example.com/firewall-hardening",
            PublishedAtUtc = DateTime.UtcNow,
            ThumbnailUrl = "https://example.com/thumb.png"
        };

        string? capturedTitle = null;
        string? capturedSourceName = null;

        repository
            .Setup(x => x.GetPagedAsync(2, 30, It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .Callback<int, int, string?, string?, CancellationToken>((_, _, title, sourceName, _) =>
            {
                capturedTitle = title;
                capturedSourceName = sourceName;
            })
            .ReturnsAsync((new List<Article> { article }, 1));

        var service = new ArticleService(repository.Object);

        var result = await service.GetPagedAsync(2, 30, "  firewall  ", "  CSOOnline  ", CancellationToken.None);

        capturedTitle.Should().Be("firewall");
        capturedSourceName.Should().Be("CSOOnline");
        result.Page.Should().Be(2);
        result.PageSize.Should().Be(30);
        result.TotalCount.Should().Be(1);
        result.Items.Should().HaveCount(1);
        result.Items.Single().Id.Should().Be(article.Id);
        result.Items.Single().Title.Should().Be(article.Title);
        result.Items.Single().SourceName.Should().Be(article.SourceName);
        repository.Verify(x => x.GetPagedAsync(2, 30, "firewall", "CSOOnline", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetPagedAsync_Should_Convert_Whitespace_Filters_To_Null()
    {
        var repository = new Mock<IArticleRepository>();
        string? capturedTitle = "not-null";
        string? capturedSourceName = "not-null";

        repository
            .Setup(x => x.GetPagedAsync(1, 20, It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .Callback<int, int, string?, string?, CancellationToken>((_, _, title, sourceName, _) =>
            {
                capturedTitle = title;
                capturedSourceName = sourceName;
            })
            .ReturnsAsync((Array.Empty<Article>(), 0));

        var service = new ArticleService(repository.Object);

        await service.GetPagedAsync(1, 20, "   ", " ", CancellationToken.None);

        capturedTitle.Should().BeNull();
        capturedSourceName.Should().BeNull();
        repository.Verify(x => x.GetPagedAsync(1, 20, null, null, It.IsAny<CancellationToken>()), Times.Once);
    }
}
