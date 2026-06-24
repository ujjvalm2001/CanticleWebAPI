using System;

namespace CanticleWEB.Domain.Models.FieldOfficer.Transaction
{
    public class Indent
    {
        public int CompanyId { get; set; }
        public int IndentBy { get; set; }
        public int BranchCode { get; set; }
        public int UnitCode { get; set; }
        public int IndentMonth { get; set; }
        public int IndentYear { get; set; }
        public DateTime IndentDate { get; set; }
        public string BillingCategory { get; set; }
        public int? IndentNumber { get; set; }

        public List<IndentItem> Items { get; set; } = new();
    }

    public class IndentItem
    {
        public string PartCode { get; set; }
        public int ItemCode { get; set; }
        public int SizeCode { get; set; }
        public int ColorCode { get; set; }
        public int MakeCode { get; set; }
        public int MUCode { get; set; }
        public decimal Qty { get; set; }
        public string Remark { get; set; }
    }

    public class PendingIndent
    {
        public int IndentNumber { get; set; }
        public string IndentForUnit { get; set; }
        public int BranchCode { get; set; }
        public string BranchName { get; set; }
        public int UnitCode { get; set; }
        public string UnitName { get; set; }
        public int IndentMonth { get; set; }
        public int IndentYear { get; set; }
        public string BillingCategory { get; set; }
        public string Status { get; set; }
    }




}
