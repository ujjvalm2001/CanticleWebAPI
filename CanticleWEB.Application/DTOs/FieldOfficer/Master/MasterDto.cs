namespace CanticleWEB.Application.DTOs.FieldOfficer.Master
{
    public class ItemDto
    {
        public int ItemCode { get; set; }
        public string? ItemName { get; set; }
        public int ItemGroupCode { get; set; }
        public int SacId { get; set; }
    }

    public class UnitDto
    {
        public int UnitCode { get; set; }
        public string? UnitName { get; set; }
        public int BranchCode { get; set; }
        public int CompanyId { get; set; }
    }

    public class SizeDto
    {
        public int SizeCode { get; set; }
        public string? SizeName { get; set; }
    }

    public class ColorDto
    {
        public int ColorCode { get; set; }
        public string? ColorName { get; set; }
    }

    public class MakeDto
    {
        public int MakeCode { get; set; }
        public string? MakeName { get; set; }
    }

    public class MeasureUnitDto
    {
        public int MeasureUnitCode { get; set; }
        public string? MeasureUnitName { get; set; }
    }
}
