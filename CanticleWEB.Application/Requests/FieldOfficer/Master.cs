using System.ComponentModel.DataAnnotations;

namespace CanticleWEB.Application.Requests.FieldOfficer.Master
{
    public class ItemRequest
    {
       
    }

    public class SizeRequest
    {
        [Required(ErrorMessage = "ItemCode is required.")]
        public int ItemCode { get; set; }
    }

    public class ColorRequest
    {
        [Required(ErrorMessage = "ItemCode is required.")]
        public int ItemCode { get; set; }

        [Required(ErrorMessage = "SizeCode is required.")]
        public int SizeCode { get; set; }
    }

    public class MakeRequest
    {
        [Required(ErrorMessage = "ItemCode is required.")]
        public int ItemCode { get; set; }

        [Required(ErrorMessage = "SizeCode is required.")]
        public int SizeCode { get; set; }

        [Required(ErrorMessage = "ColorCode is required.")]
        public int ColorCode { get; set; }
    }

    public class MeasureUnitRequest
    {
        [Required(ErrorMessage = "ItemCode is required.")]
        public int ItemCode { get; set; }

        [Required(ErrorMessage = "SizeCode is required.")]
        public int SizeCode { get; set; }

        [Required(ErrorMessage = "ColorCode is required.")]
        public int ColorCode { get; set; }

        [Required(ErrorMessage = "MakeCode is required.")]
        public int MakeCode { get; set; }
    }
}
