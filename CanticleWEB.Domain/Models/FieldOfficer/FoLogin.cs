namespace CanticleWEB.Domain.Models.FieldOfficer;

public class FoLogin
{
    public int ID { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int FoCode { get; set; }
    public int CompId { get; set; }
    public bool IsFoLogin { get; set; }
    public string? Message { get; set; } = string.Empty;
}


public class FoDashboard
{
    public int TotalItem { get; set; }
    public decimal TotalStockValue { get; set; }
    public int LowStockCount { get; set; }

    public List<LowStockItem> Items { get; set; } = new();
}


public class LowStockItem
{
    public int BranchCode { get; set; }
    public string BranchName { get; set; }
    public int FoCode { get; set; }
    public string FoName { get; set; }

    public string PartCode { get; set; }
    public int ItemCode { get; set; }
    public int SizeCode { get; set; }
    public int ColorCode { get; set; }
    public int MakeCode { get; set; }
    public int MUCode { get; set; }
    public decimal Qty { get; set; }
}