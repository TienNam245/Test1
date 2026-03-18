using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Test1.Models
{
    public class DangKy
    {
        [Key]
        [Display(Name = "Mã đăng ký")]
        public int MaDK { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Ngày đăng ký")]
        public DateTime? NgayDK { get; set; }

        [StringLength(10)]
        [Display(Name = "Mã sinh viên")]
        public string MaSV { get; set; }

        // Navigation properties
        [ForeignKey("MaSV")]
        public SinhVien SinhVien { get; set; }
        public ICollection<ChiTietDangKy> ChiTietDangKys { get; set; }
    }
}