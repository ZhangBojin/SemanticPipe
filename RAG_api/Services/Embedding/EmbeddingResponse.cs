using System.Text.Json.Serialization;

namespace RAG_api.Services.Embedding;

public class EmbeddingResponse
{
    [JsonPropertyName("object")]
    public string Object { get; set; } = string.Empty;

    public List<EmbeddingData> Data { get; set; } = [];

    public string Model { get; set; } = string.Empty;

    public EmbeddingUsage? Usage { get; set; }
}

public class EmbeddingData
{
    [JsonPropertyName("object")]
    public string Object { get; set; } = string.Empty;

    public int Index { get; set; }

    public List<float> Embedding { get; set; } = [];
}

public class EmbeddingUsage
{
    [JsonPropertyName("prompt_tokens")]
    public int PromptTokens { get; set; }

    [JsonPropertyName("total_tokens")]
    public int TotalTokens { get; set; }
}
