using System;

namespace CanticleWEB.Domain.Models.FieldOfficer.Master
{
    public class Item
    {
        public int ItemCode { get; set; }
        public string? ItemName { get; set; }
        public int ItemGroupCode { get; set; }
        public int SacId { get; set; }
    }

    public class Unit
    {
        public int UnitCode { get; set; }
        public string? UnitName { get; set; }
        public int BranchCode { get; set; }
        public int CompanyId { get; set; }
    }

    public class Size
    {
        public int SizeCode { get; set; }
        public string? SizeName { get; set; }
    }

    public class Color
    {
        public int ColorCode { get; set; }
        public string? ColorName { get; set; }
    }

    public class Make
    {
        public int MakeCode { get; set; }
        public string? MakeName { get; set; }
    }

    public class MeasureUnit
    {
        public int MeasureUnitCode { get; set; }
        public string? MeasureUnitName { get; set; }
    }
}
