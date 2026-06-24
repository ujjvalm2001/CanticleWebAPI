using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CanticleWEB.Application.Requests
{
    

    public class BranchStockRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = "Branch Code is required")]
        public int BranchCode { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "ItemCode is required")]
        public int ItemCode { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "SizeCode is required")]
        public int SizeCode { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "ColorCode is required")]
        public int ColorCode { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "makeCode is required")]
        public int MakeCode { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "MeasureUnit is required")]
        public int MeasureUnitCode { get; set; }

    }
}
