using SmartMix.Core.Domain.ValueObjects;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace SmartMix.Core.Domain.Entities;

/// <summary>
/// Информация о лицензии
/// </summary>
[DataContract]
public class LicenseInfo : Entity<int>, ICloneable<LicenseInfo>
{
    [DataMember]
    public int LicenseType { get; set; } // 1 - постоянная, 2 - временная

    [DataMember]
    public DateTime EndDate { get; set; }

    [DataMember]
    [MaxLength(100)]
    public string SerialNumber { get; set; } = string.Empty;

    [DataMember]
    [MaxLength(100)]
    public string HardwareId { get; set; } = string.Empty;

    [DataMember]
    public bool IsActive { get; set; }

    [DataMember]
    public DateTime? ActivatedAt { get; set; }

    [DataMember]
    public int MaxLines { get; set; } = 1;

    [DataMember]
    public int MaxMixers { get; set; } = 1;

    public bool IsPermanent => LicenseType == 1;
    public bool IsExpired => !IsPermanent && DateTime.Now > EndDate;
    public bool IsValid => IsActive && (IsPermanent || !IsExpired);
    public TimeSpan TimeRemaining => IsPermanent ? TimeSpan.MaxValue : EndDate - DateTime.Now;

    public LicenseInfo Clone() => (LicenseInfo)MemberwiseClone();
}

/// <summary>
/// Информация о программе
/// </summary>
[DataContract]
public class AboutProgramInfo : ICloneable<AboutProgramInfo>
{
    [DataMember]
    [MaxLength(100)]
    public string ProgramName { get; set; } = "SmartMix";

    [DataMember]
    [MaxLength(50)]
    public string Version { get; set; } = string.Empty;

    [DataMember]
    [MaxLength(50)]
    public string BuildDate { get; set; } = string.Empty;

    [DataMember]
    [MaxLength(100)]
    public string CompanyName { get; set; } = "TTS";

    [DataMember]
    [MaxLength(200)]
    public string Copyright { get; set; } = string.Empty;

    [DataMember]
    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    [DataMember]
    public LicenseInfo? License { get; set; }

    [DataMember]
    [MaxLength(50)]
    public string PlcVersion { get; set; } = string.Empty;

    [DataMember]
    [MaxLength(50)]
    public string DatabaseVersion { get; set; } = string.Empty;

    public AboutProgramInfo Clone()
    {
        var clone = (AboutProgramInfo)MemberwiseClone();
        clone.License = License?.Clone();
        return clone;
    }
}