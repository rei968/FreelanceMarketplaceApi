namespace FreelanceMarketplaceApi.Models;

public class MilestoneApprovalResult
{
    public string MilestoneId { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public decimal PlatformFee { get; set; }      // 10%
    public decimal FreelancerPayout { get; set; } // 90%
    public MilestoneStatus Status { get; set; }
    public string Message { get; set; } = string.Empty;
}
