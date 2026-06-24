using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CanticleWEB.Application.DTOs
{
    public class UnitDto
    {
        public int UnitCode { get; set; }
        public int ClientCode { get; set; }
        public string UnitName { get; set; } = string.Empty;
        public string UnitAddress { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public int PinCode { get; set; }
    }
}
