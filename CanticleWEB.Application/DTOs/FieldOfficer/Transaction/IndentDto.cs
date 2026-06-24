using System.ComponentModel.DataAnnotations;

namespace CanticleWEB.Application.DTOs.FieldOfficer.Transaction
{
    public class IndentDto
    {
        public int IndentNo { get; set; }
    }

    public class PendingIndentDto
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
