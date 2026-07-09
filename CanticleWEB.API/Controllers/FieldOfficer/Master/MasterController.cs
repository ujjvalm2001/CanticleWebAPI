using CanticleWEB.API.Models;
using CanticleWEB.Application.DTOs.FieldOfficer.Master;
using CanticleWEB.Application.Interfaces.FieldOfficer.Master;
using CanticleWEB.Application.Requests.FieldOfficer.Master;
using CanticleWEB.Domain.Models.FieldOfficer.Master;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CanticleWEB.API.Controllers.FieldOfficer
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MasterController : ControllerBase
    {
        private readonly IMasterService _masterService;
        private readonly ILogger<MasterController> _logger;

        public MasterController(IMasterService masterService, ILogger<MasterController> logger)
        {
            _masterService = masterService;
            _logger = logger;
        }

        [HttpGet("items")]
        public async Task<ActionResult<ApiResponse<List<Item>>>> GetItemsForItemRate()
        {
            try
            {
                int compId = Convert.ToInt32(User.FindFirstValue("compId"));
                var items = await _masterService.GetItemsAsync(compId);

                return Ok(ApiResponse<List<Item>>.SuccessResponse(items, "Items list fetched successfully"));
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "Unauthorized access");
                return Unauthorized(ApiResponse<List<Item>>.ErrorResponse("Unauthorized access", "UNAUTHORIZED"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching items");
                return StatusCode(500, ApiResponse<List<Item>>.ErrorResponse($"Error: {ex.Message}"));
            }
        }


        [HttpGet("Unit")]
        public async Task<ActionResult<ApiResponse<List<Item>>>> GetUnitsForUnitRate()
        {
            try
            {
                int compId = Convert.ToInt32(User.FindFirstValue("compId"));
                var items = await _masterService.GetUnitsAsync(compId);

                return Ok(ApiResponse<List<Unit>>.SuccessResponse(items, "Items list fetched successfully"));
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "Unauthorized access");
                return Unauthorized(ApiResponse<List<Item>>.ErrorResponse("Unauthorized access", "UNAUTHORIZED"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching items");
                return StatusCode(500, ApiResponse<List<Item>>.ErrorResponse($"Error: {ex.Message}"));
            }
        }

        [HttpGet("sizes")]
        public async Task<ActionResult<ApiResponse<List<Size>>>> GetSizeForItemRate([FromQuery] SizeRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<List<Size>>.ErrorResponse("Invalid parameters", "INVALID_REQUEST"));

            try
            {
                int compId = Convert.ToInt32(User.FindFirstValue("compId"));
                var sizes = await _masterService.GetSizesAsync(compId, request);

                return Ok(ApiResponse<List<Size>>.SuccessResponse(sizes, "Sizes list fetched successfully"));
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "Unauthorized access");
                return Unauthorized(ApiResponse<List<Size>>.ErrorResponse("Unauthorized access", "UNAUTHORIZED"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching sizes");
                return StatusCode(500, ApiResponse<List<Size>>.ErrorResponse($"Error: {ex.Message}"));
            }
        }

        [HttpGet("colors")]
        public async Task<ActionResult<ApiResponse<List<Color>>>> GetColorForItemRate([FromQuery] ColorRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<List<Color>>.ErrorResponse("Invalid parameters", "INVALID_REQUEST"));

            try
            {
                int compId = Convert.ToInt32(User.FindFirstValue("compId"));
                var colors = await _masterService.GetColorsAsync(compId, request);

                return Ok(ApiResponse<List<Color>>.SuccessResponse(colors, "Colors list fetched successfully"));
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "Unauthorized access");
                return Unauthorized(ApiResponse<List<Color>>.ErrorResponse("Unauthorized access", "UNAUTHORIZED"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching colors");
                return StatusCode(500, ApiResponse<List<Color>>.ErrorResponse($"Error: {ex.Message}"));
            }
        }

        [HttpGet("makes")]
        public async Task<ActionResult<ApiResponse<List<Make>>>> GetMakeForItemRate([FromQuery] MakeRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<List<Make>>.ErrorResponse("Invalid parameters", "INVALID_REQUEST"));

            try
            {
                int compId = Convert.ToInt32(User.FindFirstValue("compId"));
                var makes = await _masterService.GetMakesAsync(compId, request);

                return Ok(ApiResponse<List<Make>>.SuccessResponse(makes, "Makes list fetched successfully"));
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "Unauthorized access");
                return Unauthorized(ApiResponse<List<Make>>.ErrorResponse("Unauthorized access", "UNAUTHORIZED"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching makes");
                return StatusCode(500, ApiResponse<List<Make>>.ErrorResponse($"Error: {ex.Message}"));
            }
        }

        [HttpGet("measure-units")]
        public async Task<ActionResult<ApiResponse<List<MeasureUnit>>>> GetMeasureUnitForItemRate([FromQuery] MeasureUnitRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<List<MeasureUnit>>.ErrorResponse("Invalid parameters", "INVALID_REQUEST"));

            try
            {
                int compId = Convert.ToInt32(User.FindFirstValue("compId"));
                var measures = await _masterService.GetMeasureUnitsAsync(compId, request);

                return Ok(ApiResponse<List<MeasureUnit>>.SuccessResponse(measures, "MeasureUnits list fetched successfully"));
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "Unauthorized access");
                return Unauthorized(ApiResponse<List<MeasureUnit>>.ErrorResponse("Unauthorized access", "UNAUTHORIZED"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching measure units");
                return StatusCode(500, ApiResponse<List<MeasureUnit>>.ErrorResponse($"Error: {ex.Message}"));
            }
        }
    }
}
