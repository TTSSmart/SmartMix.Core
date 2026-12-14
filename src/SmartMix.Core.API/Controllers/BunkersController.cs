using Microsoft.AspNetCore.Mvc;
using SmartMix.Core.Application.UseCases.Bunkers;
using SmartMix.Core.Contracts.BaseModels;
using SmartMix.Core.Domain.Entities;
using SmartMix.Core.Domain.ValueObjects;

namespace SmartMix.Core.API.Controllers;

[ApiController]
[Route("api/v1/bunkers")]
public class BunkersController : ControllerBase
{
    private readonly SetBunkerComponentUseCase _setComponentUseCase;
    private readonly ToggleBunkerUseCase _toggleUseCase;
    private readonly CalibrateBunkerUseCase _calibrateUseCase;

    public BunkersController(
        SetBunkerComponentUseCase setComponentUseCase,
        ToggleBunkerUseCase toggleUseCase,
        CalibrateBunkerUseCase calibrateUseCase)
    {
        _setComponentUseCase = setComponentUseCase;
        _toggleUseCase = toggleUseCase;
        _calibrateUseCase = calibrateUseCase;
    }

    [HttpPost("component")]
    public async Task<ActionResult<ApiResponse<BunkerDto>>> SetComponent(
        [FromBody] SetBunkerComponentRequest request,
        CancellationToken ct)
    {
        var result = await _setComponentUseCase.ExecuteAsync(
            new SetBunkerComponentCommand(
                request.BunkerNumber,
                request.LineNumber,
                request.MaterialId,
                request.UserId), ct);

        return result.Success
            ? Ok(ApiResponse<BunkerDto>.Ok(MapBunker(result.Bunker!)))
            : BadRequest(ApiResponse<BunkerDto>.Fail(result.ErrorMessage!));
    }

    [HttpPost("toggle")]
    public async Task<ActionResult<ApiResponse<BunkerDto>>> Toggle(
        [FromBody] ToggleBunkerRequest request,
        CancellationToken ct)
    {
        var result = await _toggleUseCase.ExecuteAsync(
            new ToggleBunkerCommand(
                request.BunkerNumber,
                request.LineNumber,
                request.IsOn,
                request.UserId), ct);

        return result.Success
            ? Ok(ApiResponse<BunkerDto>.Ok(MapBunker(result.Bunker!)))
            : BadRequest(ApiResponse<BunkerDto>.Fail(result.ErrorMessage!));
    }

    [HttpPost("calibrate")]
    public async Task<ActionResult<ApiResponse<CalibrateBunkerResponse>>> Calibrate(
        [FromBody] CalibrateBunkerRequest request,
        CancellationToken ct)
    {
        var result = await _calibrateUseCase.ExecuteAsync(
            new CalibrateBunkerCommand(
                request.BunkerNumber,
                request.LineNumber,
                MaterialWeight.FromKg(request.ReferenceWeightKg)), ct);

        var response = new CalibrateBunkerResponse
        {
            Success = result.Success,
            ErrorMessage = result.ErrorMessage
        };

        return result.Success
            ? Ok(ApiResponse<CalibrateBunkerResponse>.Ok(response))
            : BadRequest(ApiResponse<CalibrateBunkerResponse>.Fail(result.ErrorMessage!));
    }

    private static BunkerDto MapBunker(Bunker b) => new()
    {
        Number = b.Number,
        LineNumber = 1,
        IsOn = b.IsOn,
        ComponentId = b.ComponentId,
        ComponentName = b.Component?.Name ?? string.Empty,
        Title = b.Title,
        CurrentWeightKg = b.CurrentWeight.Kilograms,
        IsActive = b.IsActive,
        IsInAlarm = b.IsInAlarm,
        AlarmMessage = b.AlarmMessage,
        HighLevel = b.HighLevel,
        LowLevel = b.LowLevel,
        FilterActive = b.FilterActive
    };
}
