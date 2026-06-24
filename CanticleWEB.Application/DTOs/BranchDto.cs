using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CanticleWEB.Application.DTOs
{
    public class BranchDto
    {
        public int BranchCode { get; set; }
        public string BranchName { get; set; } = string.Empty;
        public string BranchAddress { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public int PinCode { get; set; }
    }

    public class BranchStockDto
    {
        public int ItemCode { get; set; }
        public string ItemName { get; set; }
        public int SizeCode { get; set; }
        public string SizeName { get; set; }
        public int ColorCode { get; set; }
        public string ColorName { get; set; }
        public decimal TotalQty { get; set; }
        public string PartCodeNo { get; set; }
        public int MakeCode { get; set; }
        public string MakeName { get; set; }
        public int MeasureUnitCode { get; set; }
        public string MeasureUnitName { get; set; }
        public decimal IssueRate { get; set; }
    }
}
