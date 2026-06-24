using CanticleWEB.API.Models;
using CanticleWEB.Application.DTOs.FieldOfficer.DashBoard;
using CanticleWEB.Application.Interfaces.FieldOfficer.Dashboard;
using CanticleWEB.Domain.Models.FieldOfficer.Dashboard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class IndentDashBoardController : ControllerBase
{
    private readonly ILogger<IndentDashBoardController> _logger;
    private readonly IIndentDashBoardService _indentDashBoardService;

    public IndentDashBoardController( ILogger<IndentDashBoardController> logger, IIndentDashBoardService indentDashBoardService)
    {
        _logger = logger;
        _indentDashBoardService = indentDashBoardService;
    }



    [HttpGet("GetAllIndent")]
    public async Task<ActionResult<ApiResponse<List<IndentDashBoard>>>> GetAllIndent([FromQuery] int foCode, [FromQuery] int compId)
    {
        if ( compId <= 0)
        {
            return BadRequest(ApiResponse<List<IndentDashBoard>>.ErrorResponse("Invalid foCode or compId", "INVALID_REQUEST"));
        }

        try
        {
            var pendingIndents = await _indentDashBoardService.GetAllIndentAsync(foCode, compId);

            return Ok(ApiResponse<List<IndentDashBoard>>.SuccessResponse(pendingIndents, " All Indent list fetched successfully"));
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized access");
            return Unauthorized(ApiResponse<List<IndentDashBoard>>.ErrorResponse("Unauthorized access", "UNAUTHORIZED"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching  Indent list");
            return StatusCode(500, ApiResponse<List<IndentDashBoard>>.ErrorResponse("Internal server error"));
        }
    }

    [HttpGet("GetAllPendingIndentUsersWise")]
    public async Task<ActionResult<ApiResponse<List<IndentDashBoard>>>> GetPendingIndents([FromQuery] int foCode, [FromQuery] int compId)
    {
        if (foCode <= 0 || compId <= 0)
        {
            return BadRequest(ApiResponse<List<IndentDashBoard>>
                .ErrorResponse("Invalid foCode or compId", "INVALID_REQUEST"));
        }

        try
        {
            var pendingIndents = await _indentDashBoardService.GetPendingIndentUserWiseAsync(foCode, compId);

            return Ok(ApiResponse<List<IndentDashBoard>> .SuccessResponse(pendingIndents, "Pending Indent list fetched successfully"));
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized access");
            return Unauthorized(ApiResponse<List<IndentDashBoard>> .ErrorResponse("Unauthorized access", "UNAUTHORIZED"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching pending indents");
            return StatusCode(500,ApiResponse<List<IndentDashBoard>>.ErrorResponse("Internal server error"));
        }
    }

    [HttpGet("GetAllApprovedIndentUsersWise")]
    public async Task<ActionResult<ApiResponse<List<IndentDashBoard>>>> GetApprovedIndents([FromQuery] int foCode, [FromQuery] int compId)
    {
        if (foCode <= 0 || compId <= 0)
        {
            return BadRequest(ApiResponse<List<IndentDashBoard>>
                .ErrorResponse("Invalid foCode or compId", "INVALID_REQUEST"));
        }

        try
        {
            var ApprovedIndents = await _indentDashBoardService.GetApprovedIndentUserWiseAsync(foCode, compId);

            return Ok(ApiResponse<List<IndentDashBoard>>.SuccessResponse(ApprovedIndents, "Approved Indent list fetched successfully"));
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized access");
            return Unauthorized(ApiResponse<List<IndentDashBoard>>.ErrorResponse("Unauthorized access", "UNAUTHORIZED"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching pending indents");
            return StatusCode(500, ApiResponse<List<IndentDashBoard>>.ErrorResponse("Internal server error"));
        }
    }
    [HttpGet("GetAllRejectedIndentUsersWise")]
    public async Task<ActionResult<ApiResponse<List<IndentDashBoard>>>> GetRejectedIndents([FromQuery] int foCode, [FromQuery] int compId)
    {
        if (foCode <= 0 || compId <= 0)
        {
            return BadRequest(ApiResponse<List<IndentDashBoard>>
                .ErrorResponse("Invalid foCode or compId", "INVALID_REQUEST"));
        }

        try
        {
            var RejectedIndents = await _indentDashBoardService.GetRejectedIndentUserWiseAsync(foCode, compId);

            return Ok(ApiResponse<List<IndentDashBoard>>.SuccessResponse(RejectedIndents, "Rejected Indent list fetched successfully"));
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized access");
            return Unauthorized(ApiResponse<List<IndentDashBoard>>.ErrorResponse("Unauthorized access", "UNAUTHORIZED"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching pending indents");
            return StatusCode(500, ApiResponse<List<IndentDashBoard>>.ErrorResponse("Internal server error"));
        }
    }
}
