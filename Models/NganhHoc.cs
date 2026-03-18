using System.ComponentModel.DataAnnotations;

namespace Test1.Models
{
    public class NganhHoc
    {
        [Key]
        [StringLength(4)]
        [Display(Name = "Mã ngành")]
        public string MaNganh { get; set; }

        [StringLength(30)]
        [Display(Name = "Tên ngành")]
        public string TenNganh { get; set; }

        // Navigation property
        public ICollection<SinhVien> SinhViens { get; set; }
    }
}