using System.ComponentModel.DataAnnotations;

namespace Zvorx.Domain.Enums;

public enum ClientType
{
    [Display(Name = "Юридическое лицо")]
    Company,
    
    [Display(Name = "Индивидуальный предприниматель")]
    Entrepreneur,
    
    [Display(Name = "Физическое лицо")]
    Individual
}