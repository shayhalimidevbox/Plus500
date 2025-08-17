namespace IVS.BonusServices.BonusService.Client.ClientApi.Allocation;

public class GetAllocationsTotalAmountByFilterResultApi
{
    public bool IsSuccess { get; set; }
    public decimal TotalAmountInUserCurrency { get; set; }
    public string ErrorMessage { get; set; }
}