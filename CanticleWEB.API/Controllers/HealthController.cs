using CanticleWEB.API.Models;
using Microsoft.AspNetCore.Mvc;

namespace CanticleWEB.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[ApiVersion("1.0")]
public class HealthController : ControllerBase
{
    private readonly ILogger<HealthController> _logger;

    public HealthController(ILogger<HealthController> logger)
    {
        _logger = logger;
    }

    [HttpGet("live")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<ApiResponse> Live()
    {
        _logger.LogInformation("Health check - Live endpoint called");
        return Ok(ApiResponse.SuccessResponse("Service is live"));
    }

    [HttpGet("ready")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public ActionResult<ApiResponse> Ready()
    {
        _logger.LogInformation("Health check - Ready endpoint called");
        // Add database connectivity check here
        return Ok(ApiResponse.SuccessResponse("Service is ready"));
    }

    [HttpGet("info")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<ApiResponse<HealthInfoDto>> Info()
    {
        _logger.LogInformation("Health check - Info endpoint called");
        var info = new HealthInfoDto
        {
            Version = "1.0.0",
            Environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production",
            Timestamp = DateTime.UtcNow,
            Uptime = GC.GetTotalMemory(false) / 1024 / 1024
        };

        return Ok(ApiResponse<HealthInfoDto>.SuccessResponse(info, "Service information retrieved"));
    }
}

public class HealthInfoDto
{
    public string Version { get; set; } = string.Empty;
    public string Environment { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public long Uptime { get; set; }
}
