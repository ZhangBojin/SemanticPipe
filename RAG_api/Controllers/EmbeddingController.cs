using Microsoft.AspNetCore.Mvc;
using RAG_api.Services.Embedding;

namespace RAG_api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmbeddingController : ControllerBase
{
    private readonly IEmbeddingService _embeddingService;

    public EmbeddingController(IEmbeddingService embeddingService)
    {
        _embeddingService = embeddingService;
    }

    [HttpPost]
    public async Task<IActionResult> Embed([FromBody] string text)
    {
        var vector = await _embeddingService.GetEmbeddingAsync(text);
        return Ok(new { Dimension = vector.Length, Vector = vector });
    }
}
