using IVS.Enums;

namespace IVS.BonusServices.BonusService.Clients;

public class IvsUserRoleInfoResult
{
    public bool IsSuccess { get; set; }
    public string? ErrorMessage { get; set; }
    public IvsUserRoleInfo? Content { get; set; }
}


public class IvsUserRoleInfo
{
    public EProductType ProductType { get; set; }
    public string? LanguageCode { get; set; }
    public string FirstName { get; set; } = null!;
    public int UserId { get; set; }
    public string TimeZone { get; set; } = null!;
    public string CurrencyId { get; set; } = null!;
    public string AddressCountryCode { get; set; } = null!;
}