using System.ComponentModel.DataAnnotations;
using Zvorx.Domain.Enums;

namespace Zvorx.Domain.Entities;

public class Order : EntityBase
{
    [Display(Name = "Откуда")]
    [Required(ErrorMessage = "Укажите пункт отправления")]
    public required string RouteFrom { get; set; }

    [Display(Name = "Куда")]
    [Required(ErrorMessage = "Укажите пункт назначения")]
    public required string RouteTo { get; set; }

    [Display(Name = "Статус заказа")]
    public OrderStatus Status { get; set; } = OrderStatus.Created;

    [Display(Name = "Вес груза (т)")]
    [Range(0.01, 100, ErrorMessage = "Вес должен быть от 0.01 до 100 т")]
    public decimal Weight { get; set; }

    [Display(Name = "Объем груза (м³)")]
    public decimal CargoVolume { get; set; }

    [Display(Name = "Тип груза")]
    public string? CargoType { get; set; }

    [Display(Name = "Стоимость перевозки")]
    [Range(0, 1000000, ErrorMessage = "Стоимость должна быть положительной")]
    public decimal Price { get; set; }

    [Display(Name = "Дата загрузки")]
    public DateTime LoadingDate { get; set; } = DateTime.Now;

    [Display(Name = "Дата доставки")]
    public DateTime DeliveryDate { get; set; } = DateTime.Now.AddDays(1);

    [Display(Name = "Источник заказа")]
    public string Source { get; set; } = "Internal";

    [Display(Name = "ID заказа в ATI")]
    public string? ATIOrderId { get; set; }

    // Внешние ключи
    public int? VehicleId { get; set; }
    public int? ClientId { get; set; }

    // Навигационные свойства
    public Vehicle? Vehicle { get; set; }
    public Client? Client { get; set; }
}