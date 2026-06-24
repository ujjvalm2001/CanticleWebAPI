using CanticleWEB.API.Models;
using CanticleWEB.Application.DTOs.FieldOfficer;
using CanticleWEB.Application.DTOs.FieldOfficer.Transaction;
using CanticleWEB.Application.Interfaces.FieldOfficer;
using CanticleWEB.Application.Services.FieldOfficer;
using CanticleWEB.Domain.Models.FieldOfficer;
using CanticleWEB.Domain.Models.FieldOfficer.Transaction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CanticleWEB.API.Controllers.FieldOfficer;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FoController : ControllerBase
{
    private readonly IFoService _foService;
    private readonly ILogger<FoController> _logger;

    public FoController(IFoService foService, ILogger<FoController> logger)
    {
        _foService = foService;
        _logger = logger;
    }

    [HttpGet("FoCheckLogin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<FoLoginCheckDto>>> CheckIsFoLogin([FromQuery] int userId, [FromQuery] int compId)
    {
        try
        {
            var result = await _foService.CheckIsFoLoginAsync(userId, compId);

            return Ok(ApiResponse<FoLoginCheckDto>.SuccessResponse(result, result.Message));
        }
        catch (UnauthorizedAccessException)
        {
            _logger.LogWarning($"Unauthorized access attempt for UserId: {userId}");
            return Unauthorized(ApiResponse<FoLoginCheckDto>.ErrorResponse("Unauthorized"));
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error checking FO login: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError,
                ApiResponse<FoLoginCheckDto>.ErrorResponse($"Error: {ex.Message}"));
        }
    }



    [HttpGet("GetFoDashBoardData")]
    public async Task<ActionResult<ApiResponse<FoDashboardDataDto>>> GetFoDashBoardData(int compId, int foCode = 0, int branchCode = 0)
    {
        if (compId <= 0)
        {
            return BadRequest(
                ApiResponse<FoDashboard>.ErrorResponse(  "CompId is required", "INVALID_COMPID"));
        }

        try
        {
            var dashboard = await _foService.GetFoDashBoardDataAsync(compId, foCode, branchCode);

            if (dashboard == null)
            {
                return NotFound( ApiResponse<FoDashboard>.ErrorResponse( "No dashboard data found", "NOT_FOUND"));
            }

            return Ok( ApiResponse<FoDashboard>.SuccessResponse( dashboard, "Dashboard data fetched successfully"));
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized access");

            return Unauthorized( ApiResponse<FoDashboard>.ErrorResponse( "Unauthorized access", "UNAUTHORIZED"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Dashboard error");

            return StatusCode( StatusCodes.Status500InternalServerError, ApiResponse<FoDashboard>.ErrorResponse("Server error", "SERVER_ERROR"));
        }
    }




}
