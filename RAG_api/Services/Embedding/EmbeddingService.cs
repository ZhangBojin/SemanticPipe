using System.Net.Http.Json;
using Microsoft.Extensions.Options;

namespace RAG_api.Services.Embedding;

public class EmbeddingService : IEmbeddingService
{
    private readonly HttpClient _httpClient;
    private readonly EmbeddingServiceOptions _options;
    private readonly ILogger<EmbeddingService> _logger;

    public EmbeddingService(
        HttpClient httpClient,
        IOptions<EmbeddingServiceOptions> options,
        ILogger<EmbeddingService> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;

        _httpClient.BaseAddress = new Uri(_options.BaseUrl.TrimEnd('/'));
        _httpClient.Timeout = TimeSpan.FromSeconds(_options.TimeoutSeconds);
    }

    public async Task<float[]> GetEmbeddingAsync(string text, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(text);

        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ArgumentException("Text cannot be empty or whitespace.", nameof(text));
        }

        var request = new EmbeddingRequest
        {
            Model = _options.Model,
            Input = text
        };

        var response = await _httpClient.PostAsJsonAsync(
            "/v1/embeddings",
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var embeddingResponse = await response.Content.ReadFromJsonAsync<EmbeddingResponse>(
            cancellationToken: cancellationToken);

        if (embeddingResponse?.Data is null || embeddingResponse.Data.Count == 0)
        {
            throw new InvalidOperationException("The embedding service returned an empty response.");
        }

        return embeddingResponse.Data[0].Embedding.ToArray();
    }
}
