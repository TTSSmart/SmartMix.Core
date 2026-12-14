using Microsoft.AspNetCore.Mvc;
using SmartMix.Core.Application.UseCases.Reports;
using SmartMix.Core.Contracts.BaseModels;
using AppApplicationProtocolDto = SmartMix.Core.Application.UseCases.Reports.ApplicationProtocolDto;
using AppConsumptionReportDto = SmartMix.Core.Application.UseCases.Reports.ConsumptionReportDto;

namespace SmartMix.Core.API.Controllers;

[ApiController]
[Route("api/v1/reports")]
public class ReportsController : ControllerBase
{
    private readonly GenerateConsumptionReportUseCase _consumptionReportUseCase;
    private readonly GenerateApplicationProtocolUseCase _protocolUseCase;

    public ReportsController(
        GenerateConsumptionReportUseCase consumptionReportUseCase,
        GenerateApplicationProtocolUseCase protocolUseCase)
    {
        _consumptionReportUseCase = consumptionReportUseCase;
        _protocolUseCase = protocolUseCase;
    }

    [HttpPost("consumption")]
    public async Task<ActionResult<ApiResponse<AppConsumptionReportDto>>> GetConsumptionReport(
        [FromBody] ConsumptionReportRequest request,
        CancellationToken ct)
    {
        var result = await _consumptionReportUseCase.ExecuteAsync(
            new GenerateConsumptionReportCommand(request.From, request.To, request.LineNumber), ct);

        return Ok(ApiResponse<AppConsumptionReportDto>.Ok(result));
    }

    [HttpGet("application/{applicationId:int}")]
    public async Task<ActionResult<ApiResponse<AppApplicationProtocolDto>>> GetApplicationProtocol(
        int applicationId,
        CancellationToken ct)
    {
        var result = await _protocolUseCase.ExecuteAsync(applicationId, ct);
        return Ok(ApiResponse<AppApplicationProtocolDto>.Ok(result));
    }
}
