using Dapper;
using SmartMix.Core.Domain.ValueObjects;

namespace SmartMix.Core.Infrastructure.Persistence.TypeHandlers;

/// <summary>
/// Dapper TypeHandler для Value Object MaterialWeight (decimal кг).
/// </summary>
public class MaterialWeightTypeHandler : SqlMapper.TypeHandler<MaterialWeight>
{
    public override void SetValue(IDbDataParameter parameter, MaterialWeight value)
        => parameter.Value = value.Kilograms;

    public override MaterialWeight Parse(object value)
        => value is decimal d ? MaterialWeight.FromKg(d)
           : value is double db ? MaterialWeight.FromKg((decimal)db)
           : value is int i ? MaterialWeight.FromKg(i)
           : MaterialWeight.Zero;
}

/// <summary>
/// Dapper TypeHandler для Value Object Volume (decimal м³).
/// </summary>
public class VolumeTypeHandler : SqlMapper.TypeHandler<Volume>
{
    public override void SetValue(IDbDataParameter parameter, Volume value)
        => parameter.Value = value.CubicMeters;

    public override Volume Parse(object value)
        => value is decimal d ? Volume.FromCubicMeters(d)
           : value is double db ? Volume.FromCubicMeters((decimal)db)
           : value is int i ? Volume.FromCubicMeters(i)
           : Volume.Zero;
}

/// <summary>
/// Dapper TypeHandler для Value Object Moisture (decimal %).
/// </summary>
public class MoistureTypeHandler : SqlMapper.TypeHandler<Moisture>
{
    public override void SetValue(IDbDataParameter parameter, Moisture value)
        => parameter.Value = value.Percent;

    public override Moisture Parse(object value)
        => value is decimal d ? Moisture.FromPercent(d)
           : value is double db ? Moisture.FromPercent((decimal)db)
           : value is int i ? Moisture.FromPercent(i)
           : Moisture.Zero;
}

/// <summary>
/// Dapper TypeHandler для Value Object RecipeId (int).
/// </summary>
public class RecipeIdTypeHandler : SqlMapper.TypeHandler<RecipeId>
{
    public override void SetValue(IDbDataParameter parameter, RecipeId value)
        => parameter.Value = value.Value;

    public override RecipeId Parse(object value)
        => value is int i ? (RecipeId)i
           : value is long l ? (RecipeId)(int)l
           : RecipeId.Empty;
}

/// <summary>
/// Dapper TypeHandler для Value Object MaterialId (int).
/// </summary>
public class MaterialIdTypeHandler : SqlMapper.TypeHandler<MaterialId>
{
    public override void SetValue(IDbDataParameter parameter, MaterialId value)
        => parameter.Value = value.Value;

    public override MaterialId Parse(object value)
        => value is int i ? (MaterialId)i
           : value is long l ? (MaterialId)(int)l
           : MaterialId.Empty;
}

/// <summary>
/// Dapper TypeHandler для Value Object MixerNumber (int).
/// </summary>
public class MixerNumberTypeHandler : SqlMapper.TypeHandler<MixerNumber>
{
    public override void SetValue(IDbDataParameter parameter, MixerNumber value)
        => parameter.Value = value.Value;

    public override MixerNumber Parse(object value)
        => value is int i ? new MixerNumber { Value = (byte)i }
           : value is long l ? new MixerNumber { Value = (byte)l }
           : value is byte b ? new MixerNumber { Value = b }
           : MixerNumber.Empty;
}

/// <summary>
/// Расширение для регистрации всех TypeHandlers при старте приложения.
/// </summary>
public static class DapperTypeHandlersRegistration
{
    public static void RegisterAll()
    {
        SqlMapper.AddTypeHandler(new MaterialWeightTypeHandler());
        SqlMapper.AddTypeHandler(new VolumeTypeHandler());
        SqlMapper.AddTypeHandler(new MoistureTypeHandler());
        SqlMapper.AddTypeHandler(new RecipeIdTypeHandler());
        SqlMapper.AddTypeHandler(new MaterialIdTypeHandler());
        SqlMapper.AddTypeHandler(new MixerNumberTypeHandler());
    }
}