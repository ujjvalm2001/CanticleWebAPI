using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CanticleWEB.Application.DTOs
{
    public class CompanyDto
    {
        public int CompID { get; set; }
        public string CompName { get; set; } = string.Empty;
        public string CompAddress { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public int PinCode { get; set; }
    }
}
