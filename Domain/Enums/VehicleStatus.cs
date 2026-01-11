using System.ComponentModel.DataAnnotations;

namespace Zvorx.Domain.Enums;

public enum VehicleStatus
{
    [Display(Name = "Активен")]
    Active,
    
    [Display(Name = "В рейсе")]
    OnRoute,
    
    [Display(Name = "На обслуживании")]
    Maintenance,
    
    [Display(Name = "Сломан")]
    Broken,
    
    [Display(Name = "Списан")]
    WrittenOff
}