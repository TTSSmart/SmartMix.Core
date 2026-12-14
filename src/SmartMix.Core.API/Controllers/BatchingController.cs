using Microsoft.AspNetCore.Mvc;
using SmartMix.Core.Application.UseCases.Batching;
using SmartMix.Core.Contracts.BaseModels;
using AppBatchStatusDto = SmartMix.Core.Application.UseCases.Batching.BatchStatusDto;

namespace SmartMix.Core.API.Controllers;

[ApiController]
[Route("api/v1/batching")]
public class BatchingController : ControllerBase
{
    private readonly StartBatchUseCase _startBatchUseCase;
    private readonly DoseMaterialUseCase _doseMaterialUseCase;
    private readonly CompleteBatchUseCase _completeBatchUseCase;
    private readonly GetBatchStatusUseCase _getBatchStatusUseCase;

    public BatchingController(
        StartBatchUseCase startBatchUseCase,
        DoseMaterialUseCase doseMaterialUseCase,
        CompleteBatchUseCase completeBatchUseCase,
        GetBatchStatusUseCase getBatchStatusUseCase)
    {
        _startBatchUseCase = startBatchUseCase;
        _doseMaterialUseCase = doseMaterialUseCase;
        _completeBatchUseCase = completeBatchUseCase;
        _getBatchStatusUseCase = getBatchStatusUseCase;
    }

    [HttpPost("start")]
    public async Task<ActionResult<ApiResponse<StartBatchResponse>>> Start(
        [FromBody] StartBatchRequest request,
        CancellationToken ct)
    {
        var result = await _startBatchUseCase.ExecuteAsync(
            new StartBatchCommand(request.ApplicationId, request.MixerNumber), ct);

        var response = new StartBatchResponse
        {
            Success = result.Success,
            ErrorMessage = result.ErrorMessage,
            BatchId = result.Context?.Application.Id ?? 0
        };

        return result.Success
            ? Ok(ApiResponse<StartBatchResponse>.Ok(response))
            : BadRequest(ApiResponse<StartBatchResponse>.Fail(result.ErrorMessage!));
    }

    [HttpPost("dose")]
    public async Task<ActionResult<ApiResponse<DoseMaterialResponse>>> Dose(
        [FromBody] DoseMaterialRequest request,
        CancellationToken ct)
    {
        var result = await _doseMaterialUseCase.ExecuteAsync(
            new DoseMaterialCommand(
                request.MixerNumber,
                request.MaterialId,
                (SmartMix.Core.Domain.Services.DosingMode)(int)request.Mode), ct);

        var response = new DoseMaterialResponse
        {
            Success = result.Success,
            ErrorMessage = result.ErrorMessage,
            Command = result.Command == null
                ? null
                : new PlcDosingCommandDto
                {
                    MixerNumber = result.Command.MixerNumber,
                    BunkerNumber = result.Command.BunkerNumber,
                    TargetWeightKg = result.Command.TargetWeight.Kilograms,
                    Mode = (DosingMode)(int)result.Command.Mode
                }
        };

        return result.Success
            ? Ok(ApiResponse<DoseMaterialResponse>.Ok(response))
            : BadRequest(ApiResponse<DoseMaterialResponse>.Fail(result.ErrorMessage!));
    }

    [HttpPost("complete")]
    public async Task<ActionResult<ApiResponse<CompleteBatchResponse>>> Complete(
        [FromBody] CompleteBatchRequest request,
        CancellationToken ct)
    {
        var result = await _completeBatchUseCase.ExecuteAsync(
            new CompleteBatchCommand(request.MixerNumber, request.Success, request.ErrorMessage), ct);

        var response = new CompleteBatchResponse
        {
            Success = result.Success,
            ErrorMessage = result.ErrorMessage,
            ApplicationId = result.ApplicationId
        };

        return result.Success
            ? Ok(ApiResponse<CompleteBatchResponse>.Ok(response))
            : BadRequest(ApiResponse<CompleteBatchResponse>.Fail(result.ErrorMessage!));
    }

    [HttpGet("status/{mixerNumber:int}")]
    public async Task<ActionResult<ApiResponse<AppBatchStatusDto>>> GetStatus(int mixerNumber, CancellationToken ct)
    {
        var status = await _getBatchStatusUseCase.ExecuteAsync(mixerNumber, ct);
        return status != null
            ? Ok(ApiResponse<AppBatchStatusDto>.Ok(status))
            : NotFound(ApiResponse<AppBatchStatusDto>.Fail("Batch not found"));
    }
}
