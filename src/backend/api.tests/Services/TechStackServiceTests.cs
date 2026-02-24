using CyberPortal.Api.DTOs.TechStacks;
using CyberPortal.Api.Models;
using CyberPortal.Api.Repositories.Interfaces;
using CyberPortal.Api.Services;
using FluentAssertions;
using Moq;

namespace CyberPortal.Api.Tests.Services;

public class TechStackServiceTests
{
    [Fact]
    public async Task AddAsync_Should_Map_Request_And_Return_Dto()
    {
        var repository = new Mock<ITechStackRepository>();
        repository
            .Setup(x => x.AddAsync(It.IsAny<TechStackItem>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((TechStackItem input, CancellationToken _) =>
            {
                input.Id = Guid.NewGuid();
                return input;
            });

        var service = new TechStackService(repository.Object);
        var request = new CreateTechStackRequest
        {
            Name = "Web Server",
            Vendor = "Nginx",
            Product = "Nginx OSS",
            Version = "1.25"
        };

        var result = await service.AddAsync(Guid.NewGuid(), request, CancellationToken.None);

        result.Name.Should().Be("Web Server");
        result.Vendor.Should().Be("Nginx");
        result.Product.Should().Be("Nginx OSS");
        result.Version.Should().Be("1.25");
        repository.Verify(x => x.AddAsync(It.IsAny<TechStackItem>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}
