using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Test1.Models
{
    [Table("HocPhan")]
    public class HocPhan
    {
        [Key]
        [StringLength(6)]
        [Display(Name = "Mã học phần")]
        public string MaHP { get; set; }

        [Required]
        [StringLength(30)]
        [Display(Name = "Tên học phần")]
        public string TenHP { get; set; }

        [Display(Name = "Số tín chỉ")]
        public int? SoTinChi { get; set; }

        [Display(Name = "Số lượng")]
        public int? Soluong { get; set; }
    }
}