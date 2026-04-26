using AI.BLL.DTO;
using AI.BLL.Services;
using Microsoft.AspNetCore.Mvc;

namespace AI.API.Controllers;

[ApiController]
[Route("api/ai")]
public sealed class DiagnosisController : ControllerBase
{
    private readonly IDiagnosisService _diagnosis;

    public DiagnosisController(IDiagnosisService diagnosis)
    {
        _diagnosis = diagnosis;
    }

    /// <summary>
    /// Повертає попередній діагноз, упевненість і чек-лист перевірок.
    /// Використовується Post.API як AI-асистент першого коментаря.
    /// </summary>
    [HttpPost("diagnose")]
    [ProducesResponseType(typeof(DiagnoseResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Diagnose([FromBody] DiagnoseRequest request, CancellationToken ct)
    {
        if (request is null) return BadRequest("Порожнє тіло запиту.");
        var result = await _diagnosis.DiagnoseAsync(request, ct);
        return Ok(result);
    }

    [HttpGet("health")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Health() => Ok(new { status = "ok", service = "AI.API" });
}
