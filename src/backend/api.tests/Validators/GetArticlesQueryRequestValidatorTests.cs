using CyberPortal.Api.DTOs.Articles;
using CyberPortal.Api.Validators;
using FluentAssertions;

namespace CyberPortal.Api.Tests.Validators;

public class GetArticlesQueryRequestValidatorTests
{
    [Fact]
    public void Validate_Should_Pass_For_Default_Request()
    {
        var validator = new GetArticlesQueryRequestValidator();
        var request = new GetArticlesQueryRequest();

        var result = validator.Validate(request);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_Should_Fail_For_Invalid_Page_And_PageSize()
    {
        var validator = new GetArticlesQueryRequestValidator();
        var request = new GetArticlesQueryRequest
        {
            Page = 0,
            PageSize = 101
        };

        var result = validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == nameof(GetArticlesQueryRequest.Page));
        result.Errors.Should().Contain(x => x.PropertyName == nameof(GetArticlesQueryRequest.PageSize));
    }

    [Fact]
    public void Validate_Should_Fail_For_Overlong_Filters()
    {
        var validator = new GetArticlesQueryRequestValidator();
        var request = new GetArticlesQueryRequest
        {
            Title = new string('a', 201),
            SourceName = new string('b', 101)
        };

        var result = validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == nameof(GetArticlesQueryRequest.Title));
        result.Errors.Should().Contain(x => x.PropertyName == nameof(GetArticlesQueryRequest.SourceName));
    }
}
