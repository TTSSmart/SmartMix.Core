using SmartMix.Core.Domain.ValueObjects;
using System.Runtime.Serialization;

namespace SmartMix.Core.Domain.Entities;

/// <summary>Типизированное клонирование доменных моделей.</summary>
public interface ICloneable<out T>
{
    T Clone();
}

/// <summary>
/// Базовый класс сущности с идентификатором
/// </summary>
[DataContract]
public abstract class Entity<TId> where TId : struct
{
    [DataMember]
    public TId Id { get; protected set; }

    [DataMember]
    public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;

    [DataMember]
    public DateTime? UpdatedAt { get; protected set; }

    protected Entity() { }

    protected Entity(TId id)
    {
        Id = id;
    }

    /// <summary>Назначает идентификатор сущности после создания в хранилище.</summary>
    public void AssignId(TId id) => Id = id;

    public virtual void UpdateTimestamp() => UpdatedAt = DateTime.UtcNow;

    public virtual object Clone() => MemberwiseClone();

}

/// <summary>
/// Базовый класс для сущностей с int Id
/// </summary>
[DataContract]
public abstract class Entity : Entity<int>
{
    protected Entity() : base() { }
    protected Entity(int id) : base(id) { }
}
