using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http; 

namespace Test1.Models
{
    public class SinhVien
    {
        [Key]
        [StringLength(10)]
        [Display(Name = "Mã sinh viên")]
        public string MaSV { get; set; }

        [Required(ErrorMessage = "Họ tên không được để trống")]
        [StringLength(50)]
        [Display(Name = "Họ tên")]
        public string HoTen { get; set; }

        [StringLength(5)]
        [Display(Name = "Giới tính")]
        public string GioiTinh { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Ngày sinh")]
        public DateTime? NgaySinh { get; set; }

        [StringLength(50)]
        [Display(Name = "Hình ảnh")]
        public string Hinh { get; set; }

        [StringLength(4)]
        [Display(Name = "Mã ngành")]
        public string MaNganh { get; set; }

        // Navigation properties
        [ForeignKey("MaNganh")]
        public NganhHoc NganhHoc { get; set; }
        public ICollection<DangKy> DangKys { get; set; }

        // THÊM DÒNG NÀY ĐỂ UPLOAD HÌNH ẢNH
        [NotMapped] // Không lưu vào database
        [Display(Name = "Chọn hình ảnh")]
        public IFormFile HinhFile { get; set; }
    }
}