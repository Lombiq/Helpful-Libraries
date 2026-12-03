using Microsoft.Extensions.DependencyInjection;
using Refit;
using Shouldly;
using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Lombiq.HelpfulLibraries.Tests.UnitTests;

public class RefitCompatibilityTests
{
    [Fact]
    public async Task ReflectionClientsRemainAvailableThroughTheLibrary()
    {
        using var handler = new TestHandler();
        using var httpClient = new HttpClient(handler, disposeHandler: false) { BaseAddress = new Uri("https://example.com") };
        var client = RestService.For<ITestApi>(httpClient);
        (await client.GetAsync()).ShouldBe("test response");

        var services = new ServiceCollection();
        services.AddRefitClient<ITestApi>()
            .ConfigureHttpClient(client => client.BaseAddress = new Uri("https://example.com"))
            .ConfigurePrimaryHttpMessageHandler(() => new TestHandler());

        await using var serviceProvider = services.BuildServiceProvider();
        (await serviceProvider.GetRequiredService<ITestApi>().GetAsync()).ShouldBe("test response");
    }

    /// <summary>
    /// API used to exercise both reflection client creation paths.
    /// </summary>
    internal interface ITestApi
    {
        /// <summary>
        /// Gets the test response.
        /// </summary>
        [Get("/")]
        Task<string> GetAsync();
    }

    private sealed class TestHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("test response") });
    }
}
