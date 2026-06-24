using System.ComponentModel.DataAnnotations;

namespace CanticleWEB.Application.Requests.FieldOfficer.Transaction
{
    public class IndentRequest
    {
        [Required] public int CompanyId { get; set; }
        [Required] public int IndentBy { get; set; }
        [Required] public int BranchCode { get; set; }
        [Required] public int UnitCode { get; set; }
        [Required] public int IndentMonth { get; set; }
        [Required] public int IndentYear { get; set; }

        public DateTime IndentDate { get; set; }
        public string BillingCategory { get; set; }
        public int? PendingIndentNo { get; set; }
        [Required, MinLength(1, ErrorMessage = "At least one item is required")]
        public List<IndentItemRequest> Items { get; set; }
    }

    public class IndentItemRequest
    {
        public string PartCode { get; set; }
        public int ItemCode { get; set; }
        public int SizeCode { get; set; }
        public int ColorCode { get; set; }
        public int MakeCode { get; set; }
        public int MUCode { get; set; }
        public decimal Quantity { get; set; }
        public string? Remark { get; set; }
    }


    public class PendingIndentRequest
    {
        [Required(ErrorMessage = "companyId is required.")]
         public int CompanyId { get; set; }
        [Required(ErrorMessage = "Month is required.")]
        public int Month { get; set; }
        [Required(ErrorMessage = "Year is required.")]
        public int Year { get; set; }
        [Required(ErrorMessage = "BranchCode is required.")]
        public int BranchCode { get; set; }
         public int UnitCode { get; set; }
       
    }


}
