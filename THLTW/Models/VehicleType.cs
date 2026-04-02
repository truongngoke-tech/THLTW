using System.ComponentModel.DataAnnotations;
using THLTW.Models;

namespace THLTW.Models
{
    public class VehicleType
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên loại không được để trống")]
        [Display(Name = "Loại phương tiện")]
        public string Name { get; set; }

        public virtual ICollection<Vehicle>? Vehicles { get; set; }
    }
}