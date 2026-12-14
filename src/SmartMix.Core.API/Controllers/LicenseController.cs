using Microsoft.AspNetCore.Mvc;
using SmartMix.Core.Application.UseCases.Licenses;
using SmartMix.Core.Contracts.BaseModels;
using SmartMix.Core.Domain.Entities;

namespace SmartMix.Core.API.Controllers;

[ApiController]
[Route("api/v1/license")]
public class LicenseController : ControllerBase
{
    private readonly ActivateLicenseUseCase _activateUseCase;
    private readonly ValidateLicenseUseCase _validateUseCase;

    public LicenseController(ActivateLicenseUseCase activateUseCase, ValidateLicenseUseCase validateUseCase)
    {
        _activateUseCase = activateUseCase;
        _validateUseCase = validateUseCase;
    }

    [HttpPost("activate")]
    public async Task<ActionResult<ApiResponse<ActivateLicenseResponse>>> Activate(
        [FromBody] ActivateLicenseRequest request,
        CancellationToken ct)
    {
        var result = await _activateUseCase.ExecuteAsync(new ActivateLicenseCommand(request.SerialNumber), ct);

        var response = new ActivateLicenseResponse
        {
            Success = result.Success,
            ErrorMessage = result.ErrorMessage,
            License = MapLicense(result.License)
        };

        return result.Success
            ? Ok(ApiResponse<ActivateLicenseResponse>.Ok(response))
            : BadRequest(ApiResponse<ActivateLicenseResponse>.Fail(result.ErrorMessage!));
    }

    [HttpPost("validate")]
    public async Task<ActionResult<ApiResponse<ValidateLicenseResponse>>> Validate(
        [FromBody] ValidateLicenseRequest request,
        CancellationToken ct)
    {
        var result = await _validateUseCase.ExecuteAsync(new ValidateLicenseCommand(request.SerialNumber), ct);

        var response = new ValidateLicenseResponse
        {
            Success = result.Success,
            ErrorMessage = result.ErrorMessage,
            License = MapLicense(result.License),
            IsExpired = result.IsExpired,
            TimeRemaining = result.TimeRemaining
        };

        return Ok(ApiResponse<ValidateLicenseResponse>.Ok(response));
    }

    private static LicenseInfoDto? MapLicense(LicenseInfo? l) => l == null
        ? null
        : new LicenseInfoDto
        {
            LicenseType = l.LicenseType,
            EndDate = l.EndDate,
            SerialNumber = l.SerialNumber,
            HardwareId = l.HardwareId,
            IsActive = l.IsActive,
            ActivatedAt = l.ActivatedAt,
            MaxLines = l.MaxLines,
            MaxMixers = l.MaxMixers,
            IsPermanent = l.IsPermanent,
            IsExpired = l.IsExpired,
            TimeRemaining = l.TimeRemaining
        };
}
