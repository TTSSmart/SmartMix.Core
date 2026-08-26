using SmartMix.Core.Domain.Enums;
using SmartMix.Core.Domain.ValueObjects;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace SmartMix.Core.Domain.Entities;

/// <summary>
/// Пользователь системы
/// </summary>
[DataContract]
public class User : Entity<int>, ICloneable<User>
{
    [DataMember]
    [Required, MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    [DataMember]
    [Required, MaxLength(255)]
    public string PasswordHash { get; set; } = string.Empty;

    [DataMember]
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [DataMember]
    [MaxLength(50)]
    public string Role { get; set; } = string.Empty;

    [DataMember]
    public bool IsActive { get; set; } = true;

    [DataMember]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [DataMember]
    public DateTime? LastLoginAt { get; set; }

    [DataMember]
    public List<UserPermission> Permissions { get; set; } = new();

    public User Clone()
    {
        var clone = (User)MemberwiseClone();
        clone.Permissions = Permissions.Select(p => p.Clone()).ToList();
        return clone;
    }
}

/// <summary>
/// Права пользователя
/// </summary>
[DataContract]
public class UserPermission : Entity<int>, ICloneable<UserPermission>
{
    [DataMember]
    public int UserId { get; set; }

    [DataMember]
    [Required, MaxLength(100)]
    public string Permission { get; set; } = string.Empty;

    [DataMember]
    public bool Granted { get; set; }

    public UserPermission Clone() => (UserPermission)MemberwiseClone();
}

/// <summary>
/// Результат аутентификации
/// </summary>
[DataContract]
public class UserAuthenticationResult : ICloneable<UserAuthenticationResult>
{
    [DataMember]
    public AuthenticationResult Result { get; set; }

    [DataMember]
    public User? User { get; set; }

    [DataMember]
    [MaxLength(500)]
    public string ErrorMessage { get; set; } = string.Empty;

    [DataMember]
    public string? Token { get; set; }

    [DataMember]
    public DateTime? ExpiresAt { get; set; }

    public UserAuthenticationResult Clone()
    {
        var clone = (UserAuthenticationResult)MemberwiseClone();
        clone.User = User?.Clone();
        return clone;
    }
}

/// <summary>
/// Расширенная информация о пользователе
/// </summary>
[DataContract]
public class ExUser : ICloneable<ExUser>
{
    [DataMember]
    public User? User { get; set; }

    [DataMember]
    public UserDetails? Details { get; set; }

    [DataMember]
    public UserAuthenticationResult? AuthResult { get; set; }

    public ExUser Clone()
    {
        var clone = (ExUser)MemberwiseClone();
        clone.User = User?.Clone();
        clone.Details = Details?.Clone();
        clone.AuthResult = AuthResult?.Clone();
        return clone;
    }
}

/// <summary>
/// Детали пользователя
/// </summary>
[DataContract]
public class UserDetails : ICloneable<UserDetails>
{
    [DataMember]
    [MaxLength(100)]
    public string Email { get; set; } = string.Empty;

    [DataMember]
    [MaxLength(20)]
    public string Phone { get; set; } = string.Empty;

    [DataMember]
    [MaxLength(200)]
    public string Department { get; set; } = string.Empty;

    [DataMember]
    [MaxLength(100)]
    public string Position { get; set; } = string.Empty;

    [DataMember]
    public DateTime? BirthDate { get; set; }

    [DataMember]
    [MaxLength(500)]
    public string Notes { get; set; } = string.Empty;

    public UserDetails Clone() => (UserDetails)MemberwiseClone();
}

/// <summary>
/// Информация о пользователе для админки
/// </summary>
[DataContract]
public class UserInfo : ICloneable<UserInfo>
{
    [DataMember]
    public int Id { get; set; }

    [DataMember]
    [MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    [DataMember]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [DataMember]
    [MaxLength(50)]
    public string Role { get; set; } = string.Empty;

    [DataMember]
    public bool IsActive { get; set; }

    [DataMember]
    public DateTime CreatedAt { get; set; }

    [DataMember]
    public DateTime? LastLoginAt { get; set; }

    public UserInfo Clone() => (UserInfo)MemberwiseClone();
}