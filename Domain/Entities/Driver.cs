using System.ComponentModel.DataAnnotations;
using Zvorx.Domain.Enums;

namespace Zvorx.Domain.Entities;

public class Driver : EntityBase
{
    [Display(Name = "ФИО")]
    [Required(ErrorMessage = "Заполните ФИО водителя")]
    public required string FullName { get; set; }

    [Display(Name = "Телефон")]
    [Phone(ErrorMessage = "Некорректный формат телефона")]
    public string? Phone { get; set; }

    [Display(Name = "Email")]
    [EmailAddress(ErrorMessage = "Некорректный формат email")]
    public string? Email { get; set; }

    [Display(Name = "Номер водительского удостоверения")]
    public string? DriverLicense { get; set; }

    [Display(Name = "Категории прав")]
    public string? LicenseCategories { get; set; }

    [Display(Name = "Дата окончания прав")]
    public DateTime LicenseExpiry { get; set; } = DateTime.Now.AddYears(10);

    [Display(Name = "Статус")]
    public DriverStatus Status { get; set; } = DriverStatus.Active;

    // Навигационные свойства
    public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
}