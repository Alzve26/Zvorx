using System.ComponentModel.DataAnnotations;

namespace Zvorx.Domain.Enums;

public enum DriverStatus
{
    [Display(Name = "Активен")]
    Active,
    
    [Display(Name = "В рейсе")]
    OnRoute,
    
    [Display(Name = "Отпуск")]
    Vacation,
    
    [Display(Name = "Больничный")]
    SickLeave,
    
    [Display(Name = "Неактивен")]
    Inactive
}