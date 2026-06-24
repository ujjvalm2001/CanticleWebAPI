using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CanticleWEB.Domain.Models.FieldOfficer.Dashboard
{
    public class IndentDashBoard
    {
        public int IndentNumber { get; set; }
        public string? Indentdate { get; set; }
        public string IndentBy { get; set; } = string.Empty;
        public int BranchCode { get; set; }
        public string BranchName { get; set; } = string.Empty;

        public int UnitCode { get; set; }
        public string UnitName { get; set; } = string.Empty;
        public string IndentStatus { get; set; } = string.Empty;

        public string? ActionDate { get; set; }

        public string ActionBy { get; set; } = string.Empty;

      

    }
}
