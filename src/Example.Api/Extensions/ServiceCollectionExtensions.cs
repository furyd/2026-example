using Example.Api.Validators;

namespace Example.Api.Extensions;

/// <summary>
/// Registers API feature services in the dependency injection container.
/// </summary>
internal static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Registers scrolling dependencies, including data protection and tokenization.
        /// </summary>
        internal void EnableScrolling()
        {
            services.AddDataProtection();
            services.AddSingleton<ScrollParametersValidator>();
        }

        /// <summary>
        /// Registers paging dependencies.
        /// </summary>
        internal void EnablePaging()
        {
            services.AddSingleton<PageParametersValidator>();
        }
    }
}