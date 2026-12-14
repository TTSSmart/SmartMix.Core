using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartMix.Core.Application.UseCases.Users;
using SmartMix.Core.Contracts.BaseModels;
using SmartMix.Core.Domain.Entities;

namespace SmartMix.Core.API.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthenticateUserUseCase _authUseCase;
    private readonly ChangePasswordUseCase _changePasswordUseCase;

    public AuthController(AuthenticateUserUseCase authUseCase, ChangePasswordUseCase changePasswordUseCase)
    {
        _authUseCase = authUseCase;
        _changePasswordUseCase = changePasswordUseCase;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<AuthenticateResponse>>> Login(
        [FromBody] AuthenticateRequest request,
        CancellationToken ct)
    {
        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var result = await _authUseCase.ExecuteAsync(
            new AuthenticateCommand(request.Username, request.Password, ipAddress), ct);

        if (!result.Success)
            return Unauthorized(ApiResponse<AuthenticateResponse>.Fail(result.ErrorMessage!));

        return Ok(ApiResponse<AuthenticateResponse>.Ok(new AuthenticateResponse
        {
            Success = true,
            Token = result.Token,
            User = MapUser(result.User!)
        }));
    }

    [HttpPost("change-password")]
    public async Task<ActionResult<ApiResponse<ChangePasswordResponse>>> ChangePassword(
        [FromBody] ChangePasswordRequest request,
        CancellationToken ct)
    {
        var result = await _changePasswordUseCase.ExecuteAsync(
            new ChangePasswordCommand(request.UserId, request.CurrentPassword, request.NewPassword), ct);

        var response = new ChangePasswordResponse
        {
            Success = result.Success,
            ErrorMessage = result.ErrorMessage
        };

        return result.Success
            ? Ok(ApiResponse<ChangePasswordResponse>.Ok(response))
            : BadRequest(ApiResponse<ChangePasswordResponse>.Fail(result.ErrorMessage!));
    }

    private static UserDto MapUser(User u) => new()
    {
        Id = u.Id,
        Username = u.Username,
        Name = u.Name,
        Role = u.Role,
        IsActive = u.IsActive,
        Permissions = u.Permissions.Select(p => p.Permission).ToList()
    };
}
