using Microsoft.AspNetCore.Mvc;
using FluentValidation;
using Recam.Api.Responses;
using Recam.Service.DTOs;
using Recam.Service.Interfaces;

namespace Recam.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IValidator<LoginRequestDto> _loginValidator;

    public AuthController(IAuthService authService, IValidator<LoginRequestDto> loginValidator) 
    {
        _authService = authService;
        _loginValidator = loginValidator;
    }

    /// <summary> 
    /// Logs in with email and password, and returns a JWT token with the user's role.
    /// </summary>
    /// 
    /// <response code="200">Login succeeded. Returns token, user id, email, and role.
    /// </response>
    /// 
    /// <response code="400">Email or password is missing, or the email format is invalid.
    /// </response>
    /// 
    /// <response code="401">Email or password iss wrong.</response>
    
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequestDto request)
    {
        // validate the request 
        var validationResult = await _loginValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e=>e.ErrorMessage).ToList();
            return BadRequest(ApiResponse<object>.Fail("Validation failed", errors));
        }

        // do the login
        var result = await _authService.LoginAsync(request);

        // wrap it and return
        return Ok(ApiResponse<LoginResponseDto>.Ok(result));
    }
}
