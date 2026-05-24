namespace RAG_api.Services.Embedding;

public class EmbeddingServiceOptions
{
    public const string SectionName = "EmbeddingService";

    public string BaseUrl { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int TimeoutSeconds { get; set; }
}
