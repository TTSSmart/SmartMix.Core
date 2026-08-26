using Microsoft.AspNetCore.Mvc;
using SmartMix.Core.Application.Batching;
using SmartMix.Core.Application.Recipes;
using SmartMix.Core.Application.Bunkers;
using SmartMix.Core.Application.Reports;
using SmartMix.Core.Application.Users;
using SmartMix.Core.Application.Licenses;
using SmartMix.Core.Contracts.BaseModels;
using SmartMix.Core.Application.Common;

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
    public async Task<ActionResult<ApiResponse<StartBatchResult>>> Start([FromBody] StartBatchRequest request)
    {
        var result = await _startBatchUseCase.ExecuteAsync(new StartBatchCommand(request.ApplicationId, request.MixerNumber));
        return result.Success ? Ok(ApiResponse<StartBatchResult>.Ok(result)) : BadRequest(ApiResponse<StartBatchResult>.Fail(result.ErrorMessage!));
    }

    [HttpPost("dose")]
    public async Task<ActionResult<ApiResponse<DoseMaterialResult>>> Dose([FromBody] DoseMaterialRequest request)
    {
        var result = await _doseMaterialUseCase.ExecuteAsync(new DoseMaterialCommand(request.MixerNumber, request.MaterialId, request.Mode));
        return result.Success ? Ok(ApiResponse<DoseMaterialResult>.Ok(result)) : BadRequest(ApiResponse<DoseMaterialResult>.Fail(result.ErrorMessage!));
    }

    [HttpPost("complete")]
    public async Task<ActionResult<ApiResponse<CompleteBatchResult>>> Complete([FromBody] CompleteBatchRequest request)
    {
        var result = await _completeBatchUseCase.ExecuteAsync(new CompleteBatchCommand(request.MixerNumber, request.Success, request.ErrorMessage));
        return result.Success ? Ok(ApiResponse<CompleteBatchResult>.Ok(result)) : BadRequest(ApiResponse<CompleteBatchResult>.Fail(result.ErrorMessage!));
    }

    [HttpGet("status/{mixerNumber}")]
    public async Task<ActionResult<ApiResponse<BatchStatusDto>>> GetStatus(int mixerNumber)
    {
        var status = await _getBatchStatusUseCase.ExecuteAsync(mixerNumber);
        return status != null ? Ok(ApiResponse<BatchStatusDto>.Ok(status)) : NotFound(ApiResponse<BatchStatusDto>.Fail("Batch not found"));
    }
}

[ApiController]
[Route("api/v1/recipes")]
public class RecipesController : ControllerBase
{
    private readonly CreateRecipeUseCase _createRecipeUseCase;
    private readonly UpdateRecipeUseCase _updateRecipeUseCase;
    private readonly CalculateRecipeMaterialsUseCase _calculateUseCase;
    private readonly IRecipeRepository _recipeRepository;

    public RecipesController(
        CreateRecipeUseCase createRecipeUseCase,
        UpdateRecipeUseCase updateRecipeUseCase,
        CalculateRecipeMaterialsUseCase calculateUseCase,
        IRecipeRepository recipeRepository)
    {
        _createRecipeUseCase = createRecipeUseCase;
        _updateRecipeUseCase = updateRecipeUseCase;
        _calculateUseCase = calculateUseCase;
        _recipeRepository = recipeRepository;
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<CreateRecipeResult>>> Create([FromBody] CreateRecipeRequest request)
    {
        var result = await _createRecipeUseCase.ExecuteAsync(request);
        return result.Success ? Created($"/api/v1/recipes/{result.Recipe!.Id}", ApiResponse<RecipeDto>.Ok(MapRecipe(result.Recipe!))) : BadRequest(ApiResponse<RecipeDto>.Fail(result.ErrorMessage!));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<RecipeDto>>> Update(int id, [FromBody] UpdateRecipeRequest request)
    {
        var result = await _updateRecipeUseCase.ExecuteAsync(new UpdateRecipeCommand(id, request.Name, request.Consider, request.UseAutoCorrection, request.UserId, request.Structures));
        return result.Success ? Ok(ApiResponse<RecipeDto>.Ok(MapRecipe(result.Recipe!))) : BadRequest(ApiResponse<RecipeDto>.Fail(result.ErrorMessage!));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<RecipeDto>>> Get(int id)
    {
        var recipe = await _recipeRepository.GetByIdAsync(id);
        return recipe != null ? Ok(ApiResponse<RecipeDto>.Ok(MapRecipe(recipe))) : NotFound(ApiResponse<RecipeDto>.Fail("Recipe not found"));
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<RecipeDto>>>> GetAll()
    {
        var recipes = await _recipeRepository.GetAllAsync();
        return Ok(ApiResponse<List<RecipeDto>>.Ok(recipes.Select(MapRecipe).ToList()));
    }

    [HttpPost("calculate-materials")]
    public async Task<ActionResult<ApiResponse<CalculateMaterialsResult>>> CalculateMaterials([FromBody] CalculateMaterialsRequest request)
    {
        var recipe = await _recipeRepository.GetByIdAsync(request.RecipeId);
        if (recipe == null) return NotFound(ApiResponse<CalculateMaterialsResult>.Fail("Recipe not found"));

        var result = _calculateUseCase.Execute(new SmartMix.Core.Application.Recipes.CalculateMaterialsCommand(recipe, Volume.FromCubicMeters(request.TotalVolumeM3)));
        return Ok(ApiResponse<CalculateMaterialsResult>.Ok(result));
    }

    static RecipeDto MapRecipe(SmartMix.Core.Domain.Entities.Recipe r) => new()
    {
        Id = r.Id,
        Name = r.Name,
        Consider = r.Consider,
        UseAutoCorrection = r.UseAutoCorrection,
        UserId = r.UserId,
        EditDate = r.EditDate,
        CategoryId = r.RecipeCategory?.Id ?? 0,
        CategoryName = r.RecipeCategory?.Name ?? string.Empty,
        TimeSetId = r.RecipeTimeSettings?.Id ?? 0,
        MixerSetId = r.RecipeMixerSet?.Id ?? 0,
        Structures = r.Components?.Select(s => new RecipeStructureDto
        {
            ComponentId = s.ComponentId,
            ComponentName = s.ComponentName,
            Percentage = s.Percentage,
            TargetWeightKg = s.TargetWeight.Kilograms,
            Correct = s.Correct
        }).ToList() ?? new()
    };
}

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
    public async Task<ActionResult<ApiResponse<SetBunkerComponentResult>>> SetComponent([FromBody] SetBunkerComponentRequest request)
    {
        var result = await _setComponentUseCase.ExecuteAsync(request);
        return result.Success ? Ok(ApiResponse<BunkerDto>.Ok(MapBunker(result.Bunker!))) : BadRequest(ApiResponse<BunkerDto>.Fail(result.ErrorMessage!));
    }

    [HttpPost("toggle")]
    public async Task<ActionResult<ApiResponse<ToggleBunkerResult>>> Toggle([FromBody] ToggleBunkerRequest request)
    {
        var result = await _toggleUseCase.ExecuteAsync(request);
        return result.Success ? Ok(ApiResponse<BunkerDto>.Ok(MapBunker(result.Bunker!))) : BadRequest(ApiResponse<BunkerDto>.Fail(result.ErrorMessage!));
    }

    [HttpPost("calibrate")]
    public async Task<ActionResult<ApiResponse<CalibrateBunkerResult>>> Calibrate([FromBody] CalibrateBunkerRequest request)
    {
        var result = await _calibrateUseCase.ExecuteAsync(request);
        return result.Success ? Ok(ApiResponse<object>.Ok()) : BadRequest(ApiResponse<object>.Fail(result.ErrorMessage!));
    }

    static BunkerDto MapBunker(SmartMix.Core.Domain.Entities.Bunker b) => new()
    {
        Number = b.Number,
        LineNumber = 1,
        IsOn = b.IsOn,
        ComponentId = b.ComponentId,
        CurrentWeightKg = b.CurrentWeightKg,
        IsActive = b.IsActive
    };
}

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
    public async Task<ActionResult<ApiResponse<ConsumptionReportResponse>>> GetConsumptionReport([FromBody] ConsumptionReportRequest request)
    {
        var result = await _consumptionReportUseCase.ExecuteAsync(request);
        return Ok(ApiResponse<ConsumptionReportResponse>.Ok(result));
    }

    [HttpGet("application/{applicationId}")]
    public async Task<ActionResult<ApiResponse<ApplicationProtocolResponse>>> GetApplicationProtocol(int applicationId)
    {
        var result = await _protocolUseCase.ExecuteAsync(applicationId);
        return Ok(ApiResponse<ApplicationProtocolResponse>.Ok(result));
    }
}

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
    public async Task<ActionResult<ApiResponse<AuthenticateResult>>> Login([FromBody] AuthenticateRequest request)
    {
        var result = await _authUseCase.ExecuteAsync(request);
        return result.Success ? Ok(ApiResponse<AuthenticateResult>.Ok(new AuthenticateResult { Success = true, Token = result.Token, User = MapUser(result.User!) })) : Unauthorized(ApiResponse<AuthenticateResult>.Fail(result.ErrorMessage!));
    }

    [HttpPost("change-password")]
    public async Task<ActionResult<ApiResponse<ChangePasswordResult>>> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        var result = await _changePasswordUseCase.ExecuteAsync(request);
        return result.Success ? Ok(ApiResponse<object>.Ok()) : BadRequest(ApiResponse<object>.Fail(result.ErrorMessage!));
    }

    static UserDto MapUser(SmartMix.Core.Domain.Entities.User u) => new()
    {
        Id = u.Id,
        Username = u.Username,
        Name = u.Name,
        Role = u.Role,
        IsActive = u.IsActive
    };
}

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
    public async Task<ActionResult<ApiResponse<ActivateLicenseResult>>> Activate([FromBody] ActivateLicenseRequest request)
    {
        var result = await _activateUseCase.ExecuteAsync(request);
        return result.Success ? Ok(ApiResponse<ActivateLicenseResult>.Ok(new ActivateLicenseResult { Success = true, License = MapLicense(result.License) })) : BadRequest(ApiResponse<ActivateLicenseResult>.Fail(result.ErrorMessage!));
    }

    [HttpPost("validate")]
    public async Task<ActionResult<ApiResponse<ValidateLicenseResult>>> Validate([FromBody] ValidateLicenseRequest request)
    {
        var result = await _validateUseCase.ExecuteAsync(request);
        return Ok(ApiResponse<ValidateLicenseResult>.Ok(new ValidateLicenseResult
        {
            Success = result.Success,
            ErrorMessage = result.ErrorMessage,
            License = MapLicense(result.License),
            IsExpired = result.IsExpired,
            TimeRemaining = result.TimeRemaining
        }));
    }

    static LicenseInfoDto? MapLicense(SmartMix.Core.Domain.Entities.Licenses.LicenseInfo? l) => l == null ? null : new LicenseInfoDto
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