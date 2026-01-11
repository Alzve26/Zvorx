using System.ComponentModel.DataAnnotations;

namespace Zvorx.Domain.Enums;

public enum OrderStatus
{
    [Display(Name = "Создан")]
    Created,
    
    [Display(Name = "Подтвержден")]
    Confirmed,
    
    [Display(Name = "На загрузке")]
    Loading,
    
    [Display(Name = "В пути")]
    InTransit,
    
    [Display(Name = "На разгрузке")]
    Unloading,
    
    [Display(Name = "Выполнен")]
    Completed,
    
    [Display(Name = "Отменен")]
    Cancelled,
    
    [Display(Name = "Оплачен")]
    Paid
}