using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace ReferenceService.Tests;

public sealed class ReferenceServiceTests
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ReferenceServiceTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Critical_flow_is_correlated()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/critical-flow?delayMs=1");
        request.Headers.Add("X-Correlation-ID", "known-request");
        using var response = await _client.SendAsync(request);
        var result = await response.Content.ReadFromJsonAsync<CriticalFlowResponse>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("known-request", result!.CorrelationId);
        Assert.Equal("known-request", response.Headers.GetValues("X-Correlation-ID").Single());
    }

    [Fact]
    public async Task Controlled_dependency_failure_is_observable_and_recoverable()
    {
        using var failed = await _client.GetAsync("/critical-flow?delayMs=1&failure=error");
        using var recovered = await _client.GetAsync("/critical-flow?delayMs=1");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, failed.StatusCode);
        Assert.Equal(HttpStatusCode.OK, recovered.StatusCode);
        Assert.True(failed.Headers.Contains("X-Correlation-ID"));
    }

    [Fact]
    public async Task Health_endpoint_reports_process_state()
    {
        using var response = await _client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
