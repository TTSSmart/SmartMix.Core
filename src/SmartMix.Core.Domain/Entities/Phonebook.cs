using SmartMix.Core.Domain.ValueObjects;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace SmartMix.Core.Domain.Entities;

/// <summary>
/// Телефонная книга
/// </summary>
[DataContract]
public class Phonebook : Entity<int>, ICloneable<Phonebook>
{
    [DataMember]
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [DataMember]
    [MaxLength(20)]
    public string Phone { get; set; } = string.Empty;

    [DataMember]
    [MaxLength(100)]
    public string Email { get; set; } = string.Empty;

    [DataMember]
    [MaxLength(200)]
    public string Organization { get; set; } = string.Empty;

    [DataMember]
    [MaxLength(100)]
    public string Position { get; set; } = string.Empty;

    [DataMember]
    [MaxLength(500)]
    public string Notes { get; set; } = string.Empty;

    [DataMember]
    public int SortOrder { get; set; }

    [DataMember]
    public bool IsActive { get; set; } = true;

    public Phonebook Clone() => (Phonebook)MemberwiseClone();
}

/// <summary>
/// Элемент телефонной книги для окна
/// </summary>
[DataContract]
public class PhonebookWindowItem : ICloneable<PhonebookWindowItem>
{
    [DataMember]
    public int Id { get; set; }

    [DataMember]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [DataMember]
    [MaxLength(20)]
    public string Phone { get; set; } = string.Empty;

    public PhonebookWindowItem Clone() => (PhonebookWindowItem)MemberwiseClone();
}