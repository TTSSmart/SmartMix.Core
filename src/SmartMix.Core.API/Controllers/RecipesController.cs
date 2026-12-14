using Microsoft.AspNetCore.Mvc;
using SmartMix.Core.Application.Interfaces;
using SmartMix.Core.Application.UseCases.Recipes;
using SmartMix.Core.Contracts.BaseModels;
using SmartMix.Core.Domain.ValueObjects;
using AppRecipeStructureDto = SmartMix.Core.Application.UseCases.Recipes.RecipeStructureDto;

namespace SmartMix.Core.API.Controllers;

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
    public async Task<ActionResult<ApiResponse<RecipeDto>>> Create(
        [FromBody] CreateRecipeRequest request,
        CancellationToken ct)
    {
        var command = new CreateRecipeCommand(
            request.Name,
            request.Consider,
            request.UseAutoCorrection,
            request.UserId,
            request.CategoryId,
            request.TimeSetId,
            request.MixerSetId,
            request.Structures.Select(MapStructure).ToList());

        var result = await _createRecipeUseCase.ExecuteAsync(command, ct);

        return result.Success
            ? Created($"/api/v1/recipes/{result.Recipe!.Id}", ApiResponse<RecipeDto>.Ok(MapRecipe(result.Recipe!)))
            : BadRequest(ApiResponse<RecipeDto>.Fail(result.ErrorMessage!));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiResponse<RecipeDto>>> Update(
        int id,
        [FromBody] UpdateRecipeRequest request,
        CancellationToken ct)
    {
        var command = new UpdateRecipeCommand(
            id,
            request.Name,
            request.Consider,
            request.UseAutoCorrection,
            request.UserId,
            request.Structures?.Select(MapStructure).ToList());

        var result = await _updateRecipeUseCase.ExecuteAsync(command, ct);

        return result.Success
            ? Ok(ApiResponse<RecipeDto>.Ok(MapRecipe(result.Recipe!)))
            : BadRequest(ApiResponse<RecipeDto>.Fail(result.ErrorMessage!));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<RecipeDto>>> Get(int id, CancellationToken ct)
    {
        var recipe = await _recipeRepository.GetByIdAsync(id, ct);
        return recipe != null
            ? Ok(ApiResponse<RecipeDto>.Ok(MapRecipe(recipe)))
            : NotFound(ApiResponse<RecipeDto>.Fail("Recipe not found"));
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<RecipeDto>>>> GetAll(CancellationToken ct)
    {
        var recipes = await _recipeRepository.GetAllAsync(ct);
        return Ok(ApiResponse<List<RecipeDto>>.Ok(recipes.Select(MapRecipe).ToList()));
    }

    [HttpPost("calculate-materials")]
    public async Task<ActionResult<ApiResponse<CalculateMaterialsResult>>> CalculateMaterials(
        [FromBody] CalculateMaterialsRequest request,
        CancellationToken ct)
    {
        var recipe = await _recipeRepository.GetByIdAsync(request.RecipeId, ct);
        if (recipe == null)
            return NotFound(ApiResponse<CalculateMaterialsResult>.Fail("Recipe not found"));

        var result = _calculateUseCase.Execute(
            new CalculateMaterialsCommand(recipe, Volume.FromCubicMeters(request.TotalVolumeM3)));

        return Ok(ApiResponse<CalculateMaterialsResult>.Ok(result));
    }

    private static AppRecipeStructureDto MapStructure(CreateRecipeStructureRequest s) => new(
        s.ComponentId,
        s.ComponentName,
        s.Percentage,
        s.TargetWeightKg,
        s.Correct);

    private static RecipeDto MapRecipe(SmartMix.Core.Domain.Entities.Recipe r) => new()
    {
        Id = r.Id,
        Name = r.Name,
        Consider = r.Consider,
        UseAutoCorrection = r.UseAutoCorrection,
        UserId = r.UserId,
        EditDate = r.EditDate,
        CategoryId = r.RecipeCategory?.Id ?? 0,
        CategoryName = r.RecipeCategory?.Name ?? string.Empty,
        TimeSetId = r.TimeSetId,
        MixerSetId = r.MixerSetId,
        Structures = r.Components?.Select(s => new SmartMix.Core.Contracts.BaseModels.RecipeStructureDto
        {
            ComponentId = s.ComponentId,
            ComponentName = s.ComponentName,
            Percentage = s.Percentage,
            TargetWeightKg = s.TargetWeight.Kilograms,
            Correct = s.Correct
        }).ToList() ?? new()
    };
}
