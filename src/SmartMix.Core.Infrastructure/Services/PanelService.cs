using Microsoft.Extensions.Logging;
using SmartMix.Core.Application.Interfaces;
using SmartMix.Core.Domain.Entities;

namespace SmartMix.Core.Infrastructure.Services;

/// <summary>
/// Сервис панелей: логика отображения и управления панелями оператора.
/// Перенос из legacy TTS.SmartMix.BSU_Server.ControlPLC.Panel.PanelHandler.
/// </summary>
public class PanelService
{
    private readonly ILogger<PanelService> _logger;
    private readonly IPanelRepository _panelRepository;
    private readonly IPlcClient _plcClient;

    public PanelService(
        ILogger<PanelService> logger,
        IPanelRepository panelRepository,
        IPlcClient plcClient)
    {
        _logger = logger;
        _panelRepository = panelRepository;
        _plcClient = plcClient;
    }

    /// <summary>
    /// Получить панель по ID.
    /// </summary>
    public async Task<Panel?> GetPanelAsync(int id, CancellationToken ct = default)
    {
        return await _panelRepository.GetByIdAsync(id, ct);
    }

    /// <summary>
    /// Получить все панели.
    /// </summary>
    public async Task<IReadOnlyList<Panel>> GetAllPanelsAsync(CancellationToken ct = default)
    {
        return await _panelRepository.GetAllAsync(ct);
    }

    /// <summary>
    /// Создать панель.
    /// </summary>
    public async Task<int> CreatePanelAsync(Panel panel, CancellationToken ct = default)
    {
        var id = await _panelRepository.CreateAsync(panel, ct);
        _logger.LogInformation("Панель {Name} создана (ID: {Id})", panel.Name, id);
        return id;
    }

    /// <summary>
    /// Обновить панель.
    /// </summary>
    public async Task UpdatePanelAsync(Panel panel, CancellationToken ct = default)
    {
        await _panelRepository.UpdateAsync(panel, ct);
        _logger.LogInformation("Панель {Name} обновлена (ID: {Id})", panel.Name, panel.Id);
    }

    /// <summary>
    /// Удалить панель.
    /// </summary>
    public async Task DeletePanelAsync(int id, CancellationToken ct = default)
    {
        await _panelRepository.DeleteAsync(id, ct);
        _logger.LogInformation("Панель {Id} удалена", id);
    }
}