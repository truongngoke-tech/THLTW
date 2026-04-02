using System.ComponentModel.DataAnnotations;

namespace THLTW.Models
{
    public class Vehicle
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Biển số xe là bắt buộc")]
        [RegularExpression(@"^\d{2}[A-Z]\d-\d{5}$", ErrorMessage = "Định dạng sai (VD: 54P6-13844)")]
        [Display(Name = "Biển số xe")]
        public string BienSoXe { get; set; }

        [Required(ErrorMessage = "Thời gian là bắt buộc")]
        [Display(Name = "Thời gian vi phạm")]
        public DateTime ThoiGianViPham { get; set; }
        public string? DanhSachHinhAnh { get; set; }
        [Required(ErrorMessage = "Nội dung là bắt buộc")]
        [DataType(DataType.MultilineText)]
        [Display(Name = "Nội dung")]
        public string NoiDung { get; set; }

        [Display(Name = "Hình ảnh")]
        public string? HinhAnh { get; set; }

        [Display(Name = "Trạng thái")]
        public bool TrangThai { get; set; } = false;

        [Required]
        public int VehicleTypeId { get; set; }
        public virtual VehicleType? VehicleType { get; set; }
    }
}