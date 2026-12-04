
using Microsoft.AspNetCore.Identity;
using Recam.Common.Exceptions;
using Recam.DataAccess.Collections;
using Recam.Models.Entities;
using Recam.Repository.Interfaces;
using Recam.Service.DTOs;
using Recam.Service.Interfaces;

namespace Recam.Service.Services;

public class AuthService:IAuthService
{
    private readonly UserManager<User> _userManager;
    private readonly ITokenService _tokenService;
    private readonly IUserActivityLogRepository _userActivityLogRepository;

    public AuthService(UserManager<User> userManager, ITokenService tokenService, IUserActivityLogRepository userActivityLogRepository)
    {
        _userManager = userManager;
        _tokenService = tokenService;
        _userActivityLogRepository = userActivityLogRepository;
    }

    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null || user.IsDeleted)
        {
            await LogLoginAsync(null, request.Email, false, "User not found");
            throw new UnauthorizedException("Invalid email or password");
        }

        var isPasswordCorrect = await _userManager.CheckPasswordAsync(user, request.Password);

        if(!isPasswordCorrect)
        {
            await LogLoginAsync(user.Id, request.Email, false, "Wrong password");
            throw new UnauthorizedException("Invalid email or password");
        }

        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.First();

        var token = _tokenService.CreateToken(user, role);

        await LogLoginAsync(user.Id, request.Email, true, null);

        return new LoginResponseDto
        {
            Token = token,
            UserId = user.Id,
            Email = user.Email!,
            Role = role
        };
    }

    private async Task LogLoginAsync(string? userId, string email, bool success, string? message)
    {
        await _userActivityLogRepository.AddAsync(new UserActivityLog
        {
           UserId = userId,
           Email = email,
           Action = "Login",
           Success = success,
           Message = message 
        });
    }


}
