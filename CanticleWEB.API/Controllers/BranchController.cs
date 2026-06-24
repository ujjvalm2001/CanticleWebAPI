using CanticleWEB.API.Models;
using CanticleWEB.Application.DTOs;
using CanticleWEB.Application.DTOs.FieldOfficer.Transaction;
using CanticleWEB.Application.Interfaces;
using CanticleWEB.Application.Requests;
using CanticleWEB.Application.Requests.FieldOfficer.Transaction;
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
    public class BranchController : Controller
    {
        private readonly IBranchService _branchService;
        private readonly ILogger<BranchController> _logger;
        public BranchController(
            IBranchService branchService,
            ILogger<BranchController> logger)
        {
            _branchService = branchService;
            _logger = logger;
        }

        [HttpGet("UserBranchList")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<List<Branch>>>> GetUserBranchAsync()
        {
            try
            {
                int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                int compId = Convert.ToInt32(User.FindFirstValue("compId"));
                if (userId <= 0 && compId<=0)
                {
                    _logger.LogWarning("UserId or CompId claim missing in JWT");
                    return Unauthorized(
                        ApiResponse<List<Branch>>.ErrorResponse("Invalid token", "INVALID_TOKEN")
                    );
                }

                var userRole= User.FindFirstValue("userRole");
                _logger.LogInformation("Fetching User Branches");

                var branches = await _branchService.GetUserBranchAsync(userId,compId,userRole);
                return Ok(
                    ApiResponse<List<Branch>>.SuccessResponse(
                        branches,
                        "User Branches fetched successfully"
                    )
                );

            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning($"Unauthorized access: {ex.Message}");
                return Unauthorized(
                    ApiResponse<List<Branch>>.ErrorResponse("Unauthorized access", "UNAUTHORIZED")
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching User Branch");
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    ApiResponse<List<Branch>>.ErrorResponse(
                        "An error occurred while fetching User Branches",
                        "Branch_FETCH_ERROR"
                    )
                );
            }

        }


        [HttpPost("branchStock")]
        public async Task<ActionResult<ApiResponse<List<BranchStock>>>> GetBranchStockData([FromBody] BranchStockRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<List<BranchStock>>.ErrorResponse("Invalid parameters", "INVALID_REQUEST"));

            try
            {
                int compId = Convert.ToInt32(User.FindFirstValue("compId"));
                var stockData = await _branchService.GetBranchStockAsync(compId, request);

                return Ok(ApiResponse<List<BranchStock>>.SuccessResponse(stockData, "Branch stock fetched successfully"));
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "Unauthorized access");
                return Unauthorized(ApiResponse<List<BranchStock>>.ErrorResponse("Unauthorized access", "UNAUTHORIZED"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching stock data");
                return StatusCode(500, ApiResponse<List<BranchStock>>.ErrorResponse($"Error: {ex.Message}"));
            }
        }
    }
}
