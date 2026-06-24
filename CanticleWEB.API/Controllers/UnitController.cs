using CanticleWEB.API.Models;
using CanticleWEB.Application.DTOs;
using CanticleWEB.Application.Interfaces;
using CanticleWEB.Application.Services;
using CanticleWEB.Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CanticleWEB.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [ApiVersion("1.0")]
    [Authorize]
    public class UnitController : Controller
    {
        private readonly IUnitService _UnitService;
        private readonly ILogger<UnitController> _logger;   
        public UnitController(IUnitService unitService, ILogger<UnitController>logger)
        {
            _UnitService = unitService;
            _logger = logger;

        }
        [HttpGet("GetUnitForBranch")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<List<Unit>>>> GetUnitForBranch([FromQuery]int  branchCode)
        {
            try
            {
                int compId = Convert.ToInt32(User.FindFirstValue("compId"));
                if (compId <= 0)
                {
                    _logger.LogWarning("CompId claim missing in JWT");
                    return Unauthorized(
                        ApiResponse<List<Unit>>.ErrorResponse("Invalid token", "INVALID_TOKEN")
                    );
                }

                _logger.LogInformation("Fetching Branch Unit");

                var units = await _UnitService.GetUnitForBranch(branchCode,compId);
                return Ok(
                    ApiResponse<List<Unit>>.SuccessResponse(
                        units,
                        "Branch Unit fetched successfully"
                    )
                );

            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning($"Unauthorized access: {ex.Message}");
                return Unauthorized(
                    ApiResponse<List<Unit>>.ErrorResponse("Unauthorized access", "UNAUTHORIZED")
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching unit For Branch");
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    ApiResponse<List<Unit>>.ErrorResponse(
                        "An error occurred while fetching Branch unit",
                        "Branch_Unit_FETCH_ERROR"
                    )
                );
            }

        }
    }
}
