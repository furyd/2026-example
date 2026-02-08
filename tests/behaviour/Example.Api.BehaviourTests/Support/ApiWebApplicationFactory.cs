using Example.Api.BehaviourTests.Support.Repositories;
using Example.Domain.Features.People.Repositories.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Example.Api.BehaviourTests.Support;

/// <summary>
/// Provides a test host for API integration tests.
/// </summary>
public sealed class ApiWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly Action<IServiceCollection>? _configureOverrides;

    /// <summary>
    /// Initializes a new instance of the factory with optional overrides.
    /// </summary>
    /// <param name="configureOverrides">Optional service overrides for scenarios.</param>
    public ApiWebApplicationFactory(Action<IServiceCollection>? configureOverrides = null)
    {
        _configureOverrides = configureOverrides;
    }

    /// <summary>
    /// Configures the web host for integration testing.
    /// </summary>
    /// <param name="builder">The web host builder.</param>
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("IntegrationTests");
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IPeopleReadRepository>();
            services.RemoveAll<IPeopleWriteRepository>();

            services.AddSingleton<TestPeopleDataStore>();
            services.AddSingleton<IPeopleReadRepository, TestInMemoryReadRepository>();
            services.AddSingleton<IPeopleWriteRepository, TestInMemoryWriteRepository>();

            _configureOverrides?.Invoke(services);
        });
    }
}
