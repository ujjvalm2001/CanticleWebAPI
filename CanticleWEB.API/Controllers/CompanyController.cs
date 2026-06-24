using CanticleWEB.API.Models;
using CanticleWEB.Application.Interfaces;
using CanticleWEB.Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CanticleWEB.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[ApiVersion("1.0")]
[Authorize]
public class CompanyController : ControllerBase
{
    private readonly ICompanyService _companyService;
    private readonly ILogger<CompanyController> _logger;

    public CompanyController(
        ICompanyService companyService,
        ILogger<CompanyController> logger)
    {
        _companyService = companyService;
        _logger = logger;
    }

   
    [HttpGet("UserCompanyList")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<List<Company>>>> GetMyCompanies()
    {
        try
        {
            var UserId = User.FindFirstValue("userId");
            var compId= Convert.ToInt32(User.FindFirstValue("compId"));

            if (string.IsNullOrWhiteSpace(UserId))
            {
                _logger.LogWarning("UserId claim missing in JWT"); 
               return Unauthorized(ApiResponse<List<Company>>.ErrorResponse("Invalid token", "INVALID_TOKEN"));
            
            }
            _logger.LogInformation($"Fetching companies for UserId: {UserId}");

            var companies = await _companyService.GetCompaniesByUserAsync(UserId, compId);

            return Ok(
                ApiResponse<List<Company>>.SuccessResponse(
                    companies,
                    "Companies fetched successfully"
                )
            );
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning($"Unauthorized access: {ex.Message}");
            return Unauthorized(
                ApiResponse<List<Company>>.ErrorResponse("Unauthorized access", "UNAUTHORIZED")
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching companies");
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                ApiResponse<List<Company>>.ErrorResponse(
                    "An error occurred while fetching companies",
                    "COMPANY_FETCH_ERROR"
                )
            );
        }
    }
}
