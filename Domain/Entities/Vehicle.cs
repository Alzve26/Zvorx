using System.ComponentModel.DataAnnotations;
using Zvorx.Domain.Enums;

namespace Zvorx.Domain.Entities;

public class Vehicle : EntityBase
{
    [Display(Name = "Гос. номер")]
    [Required(ErrorMessage = "Заполните гос. номер")]
    [MaxLength(20)]
    public required string LicensePlate { get; set; }

    [Display(Name = "Модель")]
    [Required(ErrorMessage = "Заполните модель")]
    [MaxLength(100)]
    public required string Model { get; set; }

    [Display(Name = "Грузоподъемность (т)")]
    [Range(0.1, 100, ErrorMessage = "Грузоподъемность должна быть от 0.1 до 100 т")]
    public decimal Capacity { get; set; }

    [Display(Name = "Объем (м³)")]
    public decimal Volume { get; set; }

    [Display(Name = "Тип кузова")]
    public string? BodyType { get; set; }

    [Display(Name = "Статус")]
    public VehicleStatus Status { get; set; } = VehicleStatus.Active;

    [Display(Name = "VIN код")]
    public string? VIN { get; set; }

    [Display(Name = "Год выпуска")]
    public int Year { get; set; } = DateTime.Now.Year;

    // Навигационные свойства
    public ICollection<Driver> Drivers { get; set; } = new List<Driver>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}