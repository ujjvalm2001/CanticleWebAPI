using Azure.Core;
using CanticleWEB.API.Models;
using CanticleWEB.Application.DTOs;
using CanticleWEB.Application.DTOs.FieldOfficer.Master;
using CanticleWEB.Application.DTOs.FieldOfficer.Transaction;
using CanticleWEB.Application.Interfaces.FieldOfficer.Transaction;
using CanticleWEB.Application.Requests;
using CanticleWEB.Application.Requests.FieldOfficer.Master;
using CanticleWEB.Application.Requests.FieldOfficer.Transaction;
using CanticleWEB.Domain.Models.FieldOfficer.Transaction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace CanticleWEB.API.Controllers.FieldOfficer.Transaction
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class IndentController : ControllerBase
    {
        private readonly IIndentService _indentService;
        private readonly ILogger<IndentController> _logger;
        public IndentController(IIndentService indentService, ILogger<IndentController> logger)
        {
            _indentService = indentService;
            _logger = logger;
        }

        [HttpPost("GetAllPendingIndents")]
        public async Task<ActionResult<ApiResponse<List<PendingIndent>>>> GetPendingIndents(  [FromBody] PendingIndentRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ApiResponse<List<PendingIndent>> .ErrorResponse("Invalid parameters", "INVALID_REQUEST"));
            try
            {
                var pendingIndents = await _indentService.GetPendingIndentAsync(request);

                return Ok(ApiResponse<List<PendingIndent>> .SuccessResponse(pendingIndents, "Pending Indent list fetched successfully"));
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "Unauthorized access");
                return Unauthorized(ApiResponse<List<PendingIndent>>.ErrorResponse("Unauthorized access", "UNAUTHORIZED"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching pending indents");
                return StatusCode(500, ApiResponse<List<PendingIndent>>.ErrorResponse($"Error: {ex.Message}"));
            }
        }


        [HttpGet("GetPendingIndentDetail")]
        public async Task<ActionResult<ApiResponse<List<Indent>>>> GetPendingIndentDetails([FromQuery] int pendingIndentNo)
        {
            try
            {
                if (pendingIndentNo <= 0)
                {
                    return BadRequest(
                        ApiResponse<List<Indent>>.ErrorResponse("Invalid Pending Indent No")
                    );
                }

                int compId = Convert.ToInt32(User.FindFirstValue("compId"));

                var pendingIndents =
                    await _indentService.GetPenidngIndentDetailsAsync(compId, pendingIndentNo);

                return Ok(
                    ApiResponse<List<Indent>>
                    .SuccessResponse(pendingIndents, "Pending indent details fetched successfully")
                );
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "Unauthorized access");
                return Unauthorized(  ApiResponse<List<Indent>>  .ErrorResponse("Unauthorized access", "UNAUTHORIZED")
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching pending indent");
                return StatusCode(500, ApiResponse<List<Indent>> .ErrorResponse(ex.Message) );
            }
        }

        [HttpPost("SaveFoIndent")]
        public async Task<IActionResult> CreateIndent(IndentRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ApiResponse<List<IndentDto>>.ErrorResponse("Invalid parameters", "INVALID_REQUEST"));

                var indentNo = await _indentService.CreateIndentAsync(request);
                return Ok(ApiResponse<IndentDto>.SuccessResponse(new IndentDto { IndentNo = indentNo }, "Indent saved successfully"));

            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "Unauthorized access");
                return Unauthorized(ApiResponse<List<IndentDto>>.ErrorResponse("Unauthorized access", "UNAUTHORIZED"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in saving  Indent");
                return StatusCode(500, ApiResponse<List<IndentDto>>.ErrorResponse($"Error: {ex.Message}"));
            }
        }

        [HttpPut("UpdateFoIndent")]
        public async Task<IActionResult> UpdateIndent(IndentRequest request)
        {

            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ApiResponse<List<IndentDto>>.ErrorResponse("Invalid parameters", "INVALID_REQUEST"));

                var indentNo = await _indentService.UpdateIndentAsync(request);
                return Ok(ApiResponse<IndentDto>.SuccessResponse(new IndentDto { IndentNo = indentNo }, "Indent Updateed successfully"));

            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "Unauthorized access");
                return Unauthorized(ApiResponse<List<IndentDto>>.ErrorResponse("Unauthorized access", "UNAUTHORIZED"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in updating  Indent");
                return StatusCode(500, ApiResponse<List<IndentDto>>.ErrorResponse($"Error: {ex.Message}"));
            }
        }
    }
}

