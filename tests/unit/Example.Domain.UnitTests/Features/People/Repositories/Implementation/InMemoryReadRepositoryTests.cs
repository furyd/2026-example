using Example.Domain.Abstractions.Repositories.Interfaces;
using Example.Domain.Features.People.Repositories.Implementation;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;

namespace Example.Domain.UnitTests.Features.People.Repositories.Implementation;

public class InMemoryReadRepositoryTests
{
    [Fact]
    public async Task RetrieveById_WhenMissingGuid_ReturnsNull()
    {
        var repository = new InMemoryReadRepository(new NullLogger<InMemoryReadRepository>());

        var result = await repository.RetrieveById(Guid.NewGuid(), TestContext.Current.CancellationToken);

        result.Should().BeNull();
    }

    [Fact]
    public async Task RetrieveById_WhenMissingGovernmentId_ReturnsNull()
    {
        var repository = new InMemoryReadRepository(new NullLogger<InMemoryReadRepository>());

        var result = await repository.RetrieveById("missing-government-id", TestContext.Current.CancellationToken);

        result.Should().BeNull();
    }

    [Fact]
    public async Task Page_Returns_PageResults()
    {
        var repository = new InMemoryReadRepository(new NullLogger<InMemoryReadRepository>());
        var parameters = new TestPageParameters(1, 5);

        var result = await repository.Page(parameters, TestContext.Current.CancellationToken);

        result.Results.Should().NotBeNull();
        result.Results.Count.Should().BeLessThanOrEqualTo(5);
        result.PageCount.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task Scroll_Returns_ScrollResults()
    {
        var repository = new InMemoryReadRepository(new NullLogger<InMemoryReadRepository>());

        var result = await repository.Scroll(null, 5, TestContext.Current.CancellationToken);

        result.Should().NotBeNull();
        result.Count.Should().BeLessThanOrEqualTo(5);
    }

    /// <summary>
    /// Ensures page size zero falls back to the default page size.
    /// </summary>
    [Fact]
    public async Task Page_WhenPageSizeZero_UsesDefaultPageSize()
    {
        var repository = new InMemoryReadRepository(new NullLogger<InMemoryReadRepository>());
        var parameters = new TestPageParameters(1, 0);

        var result = await repository.Page(parameters, TestContext.Current.CancellationToken);

        result.Results.Should().NotBeNull();
        result.Results.Count.Should().BeLessThanOrEqualTo(10);
        result.PageCount.Should().BeGreaterThan(0);
    }

    private sealed record TestPageParameters(int PageNumber, int PageSize) : IPageParameters;
}
