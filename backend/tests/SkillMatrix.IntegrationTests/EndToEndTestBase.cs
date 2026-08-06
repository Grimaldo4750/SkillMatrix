using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using SkillMatrix.Application.Common.Responses;
using Xunit;

namespace SkillMatrix.IntegrationTests;

/// <summary>Shared HTTP helpers for the end-to-end suite: an authenticated client and envelope decoding.</summary>
public abstract class EndToEndTestBase : IClassFixture<TestWebApplicationFactory>
{
    private static readonly JsonSerializerOptions SerializerOptions = new() { PropertyNameCaseInsensitive = true };

    private readonly TestWebApplicationFactory factory;

    /// <summary>Creates the test class over the shared in-process host.</summary>
    /// <param name="factory">The factory hosting the API against an isolated in-memory database.</param>
    protected EndToEndTestBase(TestWebApplicationFactory factory) => this.factory = factory;

    /// <summary>Creates an <see cref="HttpClient" /> presenting the given bearer token, or none when null.</summary>
    /// <param name="token">The simulated bearer token to present.</param>
    /// <returns>A client scoped to the shared in-process host.</returns>
    protected HttpClient CreateClient(string? token)
    {
        var client = factory.CreateClient();

        if (token is not null)
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        return client;
    }

    /// <summary>Reads a response body as the envelope shape every endpoint returns.</summary>
    /// <typeparam name="T">The kind of payload the response carries.</typeparam>
    /// <param name="response">The HTTP response to decode.</param>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns>The decoded envelope.</returns>
    protected static async Task<Envelope<T>> ReadEnvelopeAsync<T>(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        var envelope = await response.Content.ReadFromJsonAsync<Envelope<T>>(SerializerOptions, cancellationToken);
        return envelope ?? throw new InvalidOperationException("The response carried no envelope body.");
    }
}
