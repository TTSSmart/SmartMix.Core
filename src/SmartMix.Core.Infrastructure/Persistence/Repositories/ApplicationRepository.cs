using Dapper;
using Microsoft.Extensions.Logging;
using Npgsql;
using SmartMix.Core.Application.Interfaces;
using SmartMix.Core.Domain.Entities;
using SmartMix.Core.Domain.Enums;
using ApplicationEntity = SmartMix.Core.Domain.Entities.Application;
using SmartMix.Core.Domain.ValueObjects;

namespace SmartMix.Core.Infrastructure.Persistence.Repositories;

public class ApplicationRepository : IApplicationRepository
{
    private readonly ISmartMixDatabase _database;
    private readonly ILogger<ApplicationRepository> _logger;

    public ApplicationRepository(ISmartMixDatabase database, ILogger<ApplicationRepository> logger)
    {
        _database = database;
        _logger = logger;
    }

    public async Task<ApplicationEntity?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        const string sql = @"SELECT * FROM applications WHERE id = @Id";
        using var conn = _database.GetConnection();
        return await conn.QueryFirstOrDefaultAsync<ApplicationEntity>(sql, new { Id = id });
    }

    public async Task<ApplicationEntity?> GetByIdWithLayersAsync(int id, CancellationToken ct = default)
    {
        const string sql = @"
            SELECT a.*, l.* FROM applications a
            LEFT JOIN application_layers l ON a.id = l.application_id
            WHERE a.id = @Id
            ORDER BY l.number";

        using var conn = _database.GetConnection();
        var dict = new Dictionary<int, ApplicationEntity>();

        var result = await conn.QueryAsync<ApplicationEntity, ApplicationLayer, ApplicationEntity>(
            sql,
            (app, layer) =>
            {
                if (!dict.TryGetValue(app.Id, out var a))
                {
                    a = app;
                    a.Layers = new List<ApplicationLayer>();
                    dict[app.Id] = a;
                }
                if (layer != null && layer.Id > 0)
                    a.Layers.Add(layer);
                return a;
            },
            new { Id = id },
            splitOn: "id");

        return result.FirstOrDefault();
    }

    public async Task<IReadOnlyList<ApplicationEntity>> GetActiveAsync(int lineNumber, CancellationToken ct = default)
    {
        const string sql = @"SELECT * FROM applications 
            WHERE line_number = @LineNumber AND is_completed = false AND is_deleted = false
            ORDER BY order_num";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<ApplicationEntity>(sql, new { LineNumber = lineNumber })).ToList();
    }

    public async Task<IReadOnlyList<ApplicationEntity>> GetByStatusAsync(ApplicationStatus status, int lineNumber, CancellationToken ct = default)
    {
        const string sql = @"SELECT * FROM applications 
            WHERE line_number = @LineNumber AND batch_phase = @Status
            ORDER BY order_num";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<ApplicationEntity>(sql, new { LineNumber = lineNumber, Status = (int)status })).ToList();
    }

    public async Task<int> CreateAsync(ApplicationEntity ApplicationEntity, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO applications (waybill, client_id, car_id, volume, fact_volume, volume_current, 
                creation_time, start_time, end_time, is_completed, is_deleted, creator_id, user_id, 
                mixer_number, order_num, batch_phase, train_mode, is_speed_app, last_save_batch_num,
                is_running, is_edit_lock, product_id, unloading_point, correct_water_panel, start_auto,
                line_number, _1c_guid, _1c_number)
            VALUES (@WayBill, @ClientId, @CarId, @Volume, @FactVolume, @VolumeCurrent,
                @CreationTime, @StartTime, @EndTime, @IsCompleted, @IsDeleted, @CreatorId, @UserId,
                @MixerNumber, @Order, @BatchPhase, @TrainMode, @IsSpeedApp, @LastSaveBatchNum,
                @IsRunning, @IsEditLock, @ProductId, @UnloadingPoint, @CorrectWaterPanel, @StartAuto,
                @LineNumber, @_1CGuid, @_1CNumber);
            RETURNING id;";

        using var conn = _database.GetConnection();
        return await conn.ExecuteScalarAsync<int>(sql, ApplicationEntity);
    }

    public async Task UpdateAsync(ApplicationEntity ApplicationEntity, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE applications SET
                waybill = @WayBill, client_id = @ClientId, car_id = @CarId,
                volume = @Volume, fact_volume = @FactVolume, volume_current = @VolumeCurrent,
                start_time = @StartTime, end_time = @EndTime, is_completed = @IsCompleted,
                is_deleted = @IsDeleted, user_id = @UserId, mixer_number = @MixerNumber,
                order_num = @Order, batch_phase = @BatchPhase, train_mode = @TrainMode,
                is_speed_app = @IsSpeedApp, last_save_batch_num = @LastSaveBatchNum,
                is_running = @IsRunning, is_edit_lock = @IsEditLock, product_id = @ProductId,
                unloading_point = @UnloadingPoint, correct_water_panel = @CorrectWaterPanel,
                start_auto = @StartAuto, _1c_guid = @_1CGuid, _1c_number = @_1CNumber
            WHERE id = @Id";

        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, ApplicationEntity);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        const string sql = "UPDATE applications SET is_deleted = true WHERE id = @Id";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, new { Id = id });
    }

    public async Task<ApplicationEntity?> GetNextInQueueAsync(int mixerNumber, CancellationToken ct = default)
    {
        const string sql = @"SELECT * FROM applications 
            WHERE mixer_number = @MixerNumber AND is_running = false AND is_completed = false AND is_deleted = false
            ORDER BY order_num LIMIT 1";
        using var conn = _database.GetConnection();
        return await conn.QueryFirstOrDefaultAsync<ApplicationEntity>(sql, new { MixerNumber = mixerNumber });
    }

    public async Task<IReadOnlyList<ApplicationEntity>> GetByClientAsync(int clientId, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM applications WHERE client_id = @ClientId ORDER BY creation_time DESC";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<ApplicationEntity>(sql, new { ClientId = clientId })).ToList();
    }

    public async Task<IReadOnlyList<ApplicationEntity>> GetByCarAsync(int carId, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM applications WHERE car_id = @CarId ORDER BY creation_time DESC";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<ApplicationEntity>(sql, new { CarId = carId })).ToList();
    }

    public async Task<IReadOnlyList<ApplicationEntity>> GetCompletedAsync(int lineNumber, DateTime? from = null, DateTime? to = null, CancellationToken ct = default)
    {
        const string sql = @"
            SELECT * FROM applications
            WHERE line_number = @LineNumber AND is_completed = true AND is_deleted = false
              AND (@From IS NULL OR creation_time >= @From)
              AND (@To IS NULL OR creation_time <= @To)
            ORDER BY creation_time DESC;";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<ApplicationEntity>(sql, new { LineNumber = lineNumber, From = from, To = to })).ToList();
    }

    public async Task<IReadOnlyList<ApplicationEntity>> SearchAsync(string term, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM applications WHERE waybill ILIKE @Term ORDER BY creation_time DESC";
        using var conn = _database.GetConnection();
        return (await conn.QueryAsync<ApplicationEntity>(sql, new { Term = $"%{term}%" })).ToList();
    }

    public async Task UpdatePhaseAsync(int applicationId, int phase, CancellationToken ct = default)
    {
        const string sql = "UPDATE applications SET batch_phase = @Phase WHERE id = @Id";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, new { Id = applicationId, Phase = phase });
    }

    public async Task UpdateStatusAsync(int applicationId, bool isRunning, bool isCompleted, CancellationToken ct = default)
    {
        const string sql = "UPDATE applications SET is_running = @IsRunning, is_completed = @IsCompleted WHERE id = @Id";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, new { Id = applicationId, IsRunning = isRunning, IsCompleted = isCompleted });
    }

    public async Task SetDeletedAsync(int applicationId, bool isDeleted, CancellationToken ct = default)
    {
        const string sql = "UPDATE applications SET is_deleted = @IsDeleted WHERE id = @Id";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, new { Id = applicationId, IsDeleted = isDeleted });
    }

    public async Task SetApplicationCorrectAsync(int applicationId, int componentId, decimal correction, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE application_layers SET correct_water_panel = @Correction
            WHERE application_id = @ApplicationId;";
        using var conn = _database.GetConnection();
        await conn.ExecuteAsync(sql, new { ApplicationId = applicationId, Correction = correction });
    }
}