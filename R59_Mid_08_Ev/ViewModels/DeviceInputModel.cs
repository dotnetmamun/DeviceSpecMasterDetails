using DeviceSpecMasterDetails.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DeviceSpecMasterDetails.ViewModels
{
    public class DeviceInputModel
    {
        public int DeviceId { get; set; }
        [Required, StringLength(40)]
        public string DeviceName { get; set; } = default!;
        [Required, EnumDataType(typeof(DeviceType))]
        public DeviceType DeviceType { get; set; } = default!;
        [Required, Column(TypeName = "date")]
        public DateTime? RealeseDate { get; set; }
        [Required, Column(TypeName = "money")]
        public decimal? Price { get; set; }
        [Required]
        public IFormFile Picture { get; set; } = default!;
        public bool InStock { get; set; }
        public  List<Spec> Specs { get; set; } = new List<Spec>();
    }
}
