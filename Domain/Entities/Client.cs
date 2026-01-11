using System.ComponentModel.DataAnnotations;
using Zvorx.Domain.Enums;

namespace Zvorx.Domain.Entities;

public class Client : EntityBase
{
    [Display(Name = "Контактное лицо")]
    public string? ContactPerson { get; set; }

    [Display(Name = "Телефон")]
    [Phone(ErrorMessage = "Некорректный формат телефона")]
    public string? Phone { get; set; }

    [Display(Name = "Email")]
    [EmailAddress(ErrorMessage = "Некорректный формат email")]
    public string? Email { get; set; }

    [Display(Name = "Адрес")]
    public string? Address { get; set; }

    [Display(Name = "ИНН")]
    public string? INN { get; set; }

    [Display(Name = "Тип клиента")]
    public ClientType Type { get; set; } = ClientType.Company;

    // Навигационные свойства
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}