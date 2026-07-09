using CanticleWEB.API.Models;
using CanticleWEB.Application.DTOs;
using CanticleWEB.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CanticleWEB.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[ApiVersion("1.0")]
public class LoginController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<LoginController> _logger;

    public LoginController(IAuthService authService, ILogger<LoginController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    [HttpPost("authenticate")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<LoginResponseDto>>> Authenticate([FromBody] LoginDto loginDto)
    {
        try
        {
            _logger.LogInformation($"Login attempt for UserId: {loginDto.UserId}");

            var result = await _authService.LoginAsync(loginDto);

            _logger.LogInformation($"User {loginDto.UserId} logged in successfully");

            return Ok(ApiResponse<LoginResponseDto>.SuccessResponse(result, "Login successful"));
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning($"Unauthorized login attempt: {ex.Message}");
            return Unauthorized(ApiResponse<LoginResponseDto>.ErrorResponse("Invalid UserId or Password", "INVALID_CREDENTIALS"));
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error during login: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError,
                ApiResponse<LoginResponseDto>.ErrorResponse("An error occurred during login", "LOGIN_ERROR"));
        }
    }

   
    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ApiResponse<LoginResponseDto>>> Login(loginRequest loginreq)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(loginreq.UserId) || string.IsNullOrWhiteSpace(loginreq.Password))
            {
                return BadRequest(ApiResponse<LoginResponseDto>.ErrorResponse("UserId and Password are required", "MISSING_CREDENTIALS"));
            }

            _logger.LogInformation($"Login attempt for UserId: {loginreq.UserId}");

            var loginDto = new LoginDto { UserId = loginreq.UserId, Password = loginreq.Password };
            var result = await _authService.LoginAsync(loginDto);

            _logger.LogInformation($"User {loginreq.UserId} logged in successfully");

            return Ok(ApiResponse<LoginResponseDto>.SuccessResponse(result, "Login successful"));
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning($"Unauthorized login attempt: {ex.Message}");
            return Unauthorized(ApiResponse<LoginResponseDto>.ErrorResponse("Invalid UserId or Password", "INVALID_CREDENTIALS"));
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error during login: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError,
                ApiResponse<LoginResponseDto>.ErrorResponse("An error occurred during login", "LOGIN_ERROR"));
        }
    }

    [HttpPost("UserCreate")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create([FromBody] UserCreateDto request)
    {
        try
        {


           // _logger.LogInformation($"Forgot password request for Email: {request.Email}");

            bool result = await _authService.CreateUserAsync(request);


           // _logger.LogInformation($"OTP sent successfully to Email: {request.Email}");

            return Ok(ApiResponse<string>.SuccessResponse(null, "Insert Successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error during forgot password for Email: {request?.UserID}");
            return StatusCode(StatusCodes.Status500InternalServerError,
                ApiResponse<string>.ErrorResponse("An error occurred", "File insert"));
        }
    }

    [HttpPost("UpdateCreate")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateCreate([FromBody] UserUpdateDto request)
    {
        try
        {


            // _logger.LogInformation($"Forgot password request for Email: {request.Email}");

            bool result = await _authService.UpdateUserAsync(request);


            // _logger.LogInformation($"OTP sent successfully to Email: {request.Email}");

            return Ok(ApiResponse<string>.SuccessResponse(null, "Updated Successfully"));
        }
        catch (Exception ex)
        {
            //_logger.LogError(ex, $"Error during forgot password for Email: {request?.UserID}");
            return StatusCode(StatusCodes.Status500InternalServerError,
                ApiResponse<string>.ErrorResponse("An error occurred", "File Update"));
        }
    }


    [HttpPost("forgot-password")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequestDto request)
    {
        try
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Email))
            {
                return BadRequest(ApiResponse<string>.ErrorResponse( "Email is required", "EMAIL_REQUIRED"));
            }

            _logger.LogInformation($"Forgot password request for Email: {request.Email}");

            bool result = await _authService.SendForgotPasswordOtpAsync(request.Email, request.UserId, request.CompanyId);


            _logger.LogInformation($"OTP sent successfully to Email: {request.Email}");

            return Ok(ApiResponse<string>.SuccessResponse(  null,"OTP sent to email"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error during forgot password for Email: {request?.Email}");
            return StatusCode( StatusCodes.Status500InternalServerError,
                ApiResponse<string>.ErrorResponse( "An error occurred while sending OTP", "FORGOT_PASSWORD_ERROR"));
        }
    }

    [HttpPost("reset-password")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequestDto request)
    {
        try
        {
            if (request == null ||
                string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Otp) ||
                string.IsNullOrWhiteSpace(request.NewPassword))
            {
                return BadRequest(ApiResponse<string>.ErrorResponse( "Email, OTP and New Password are required","INVALID_REQUEST"));
            }

            _logger.LogInformation($"Reset password attempt for Email: {request.Email}");

            bool result = await _authService.VerifyOtpAndResetPasswordAsync(request);
            if (!result)
            {
                _logger.LogWarning($"Invalid OTP or expired OTP for Email: {request.Email}");
                return BadRequest(ApiResponse<string>.ErrorResponse(
                    "Invalid or expired OTP",
                    "OTP_INVALID"));
            }
            _logger.LogInformation($"Password reset successful for Email: {request.Email}");

            return Ok(ApiResponse<string>.SuccessResponse( null,"Password reset successful"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error during password reset for Email: {request?.Email}");
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                ApiResponse<string>.ErrorResponse( "An error occurred during password reset","RESET_PASSWORD_ERROR"));
        }
    }


    [HttpPost("UnitCreate")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UnitCreate([FromBody] UnitMaster request)
    {
        try
        {
            bool result = await _authService.CreateUnitAsync(request);

            return Ok(ApiResponse<string>.SuccessResponse(null, "Insert Successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error during forgot password for Email:");
            return StatusCode(StatusCodes.Status500InternalServerError,
                ApiResponse<string>.ErrorResponse("An error occurred", "File insert"));
        }
    }


    [HttpPost("UnitUpdate")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UnitUpdate([FromBody] UnitMaster request)
    {
        try
        {
            bool result = await _authService.UpdateUnitAsync(request);
            return Ok(ApiResponse<string>.SuccessResponse(null, "Updated Successfully"));
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError,
                ApiResponse<string>.ErrorResponse("An error occurred", "File Update"));
        }
    }



    [HttpPost("EmployeeCreate")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]                                                                                                                                                                         
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> EmpCreate([FromBody] EMPMasterDto request)
    {
        try
        {
            bool result = await _authService.CreateEmpAsync(request);

            return Ok(ApiResponse<string>.SuccessResponse(null, "Insert Successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error during forgot password for Email:");
            return StatusCode(StatusCodes.Status500InternalServerError,
                ApiResponse<string>.ErrorResponse("An error occurred", "File insert"));
        }
    }


    [HttpPost("EmployeeUpdate")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> EmpUpdate([FromBody] EmpUpdateDto request)
    {
        try
        {
            bool result = await _authService.UpdateEmpAsync(request);
            return Ok(ApiResponse<string>.SuccessResponse(null, "Updated Successfully"));
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError,
                ApiResponse<string>.ErrorResponse("An error occurred", "File Update"));
        }
    }
}
