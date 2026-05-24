# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Build / Run

```bash
dotnet build          # build
dotnet run            # run (defaults to http profile on port 5228)
```

The project targets `net10.0` with nullable enabled and implicit usings. No test project exists yet.

## Architecture

.NET 10 Web API project. Code is organized by **feature folders** — each service group lives together under a single directory.

### Embedding service (`Services/Embedding/`)

Calls a locally deployed HuggingFace TEI (Text Embeddings Inference) instance running `BAAI/bge-base-zh-v1.5`. TEI exposes an OpenAI-compatible `/v1/embeddings` endpoint.

- **`IEmbeddingService`** — single `GetEmbeddingAsync(string text)` method, returns `float[]`
- **`EmbeddingService`** — typed `HttpClient` via `AddHttpClient`, POSTs to `/v1/embeddings`, deserializes the OpenAI-format response, returns the first embedding vector
- **`EmbeddingServiceOptions`** — bound from `appsettings.json` section `EmbeddingService`, fields: `BaseUrl`, `Model`, `TimeoutSeconds`

### DI registration (Program.cs)

- `builder.Services.Configure<EmbeddingServiceOptions>(…)` — binds config section
- `builder.Services.AddHttpClient<IEmbeddingService, EmbeddingService>()` — typed client, sets `BaseAddress` and `Timeout` from options in the constructor

### API surface

- `POST /api/embedding` with a raw string body → returns `{ dimension, vector }`
- Swagger UI available at `/swagger` in Development

## Configuration

`EmbeddingService` section in `appsettings.json` controls model URL, model name, and timeout. Default values in `EmbeddingServiceOptions` are empty — the JSON config must provide real values.

## Key conventions

- New services follow the feature-folder pattern: `Services/<FeatureName>/` containing the interface, implementation, options, and any DTOs, all in namespace `RAG_api.Services.<FeatureName>`
- Controllers go in `Controllers/`
- Uses `System.Text.Json` (built-in), no third-party JSON libraries
- All external HTTP calls go through `IHttpClientFactory` (via typed `AddHttpClient`)
