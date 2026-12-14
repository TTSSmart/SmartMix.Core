using Dapper;
using Microsoft.Extensions.Logging;
using Npgsql;
using SmartMix.Core.Application.Interfaces;
using SmartMix.Core.Domain.Entities;

namespace SmartMix.Core.Infrastructure.Persistence.Repositories;

public class PanelRepository : IPanelRepository
{
    private readonly ISmartMixDatabase _database;
    private readonly ILogger<PanelRepository> _logger;

    public PanelRepository(ISmartMixDatabase database, ILogger<PanelRepository> logger)
    {
        _database = database;
        _logger = logger;
    }

    public async Task<Panel?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM panels WHERE id = @Id";
        using var conn = _database.GetConnection();
        var panel = await conn.QueryFirstOrDefaultAsync<Panel>(sql, new { Id = id });
        if (panel != null)
        {
            const string elSql = "SELECT * FROM panel_elements WHERE panel_id = @Id";
            panel.Elements = (await conn.QueryAsync<PanelElement>(elSql, new { Id = id })).ToList();
        }
        return panel;
    }

    public async Task<IReadOnlyList<Panel>> GetAllAsync(CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM panels ORDER BY name";
        using var conn = _database.GetConnection();
        var panels = (await conn.QueryAsync<Panel>(sql)).ToList();
        foreach (var p in panels)
        {
            const string elSql = "SELECT * FROM panel_elements WHERE panel_id = @Id";
            p.Elements = (await conn.QueryAsync<PanelElement>(elSql, new { Id = p.Id })).ToList();
        }
        return panels;
    }

    public async Task<int> CreateAsync(Panel panel, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO panels (name, line_number, address, is_enabled)
            VALUES (@Name, @LineNumber, @Address, @IsEnabled);
            RETURNING id;";
        using var conn = _database.GetConnection();
        var id = await conn.ExecuteScalarAsync<int>(sql, panel);
        if (panel.Elements != null)
        {
            foreach (var el in panel.Elements)
            {
                const string elSql = @"
                    INSERT INTO panel_elements (panel_id, name, register_address, register_type, x, y, width, height, is_visible)
                    VALUES (@PanelId, @Name, @RegisterAddress, @RegisterType, @X, @Y, @Width, @Height, @IsVisible);
                    RETURNING id;";
                await conn.ExecuteScalarAsync<int>(elSql, new
                {
                    PanelId = id,
                    el.Name,
                    el.RegisterAddress,
                    el.RegisterType,
                    el.X,
                    el.Y,
                    el.Width,
                    el.Height,
                    el.IsVisible
                });
            }
        }
        return id;
    }

    public async Task UpdateAsync(Panel panel, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE panels SET
                name = @Name, line_number = @LineNumber, address = @Address, is_enabled = @IsEnabled
            WHERE id = @Id";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, panel);
    }

    public async Task<IReadOnlyList<Panel>> SearchAsync(string term, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM panels WHERE name ILIKE @Term ORDER BY name";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<Panel>(sql, new { Term = $"%{term}%" })).ToList();
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        const string sql = "DELETE FROM panels WHERE id = @Id";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, new { Id = id });
    }
}