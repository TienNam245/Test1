using System.ComponentModel.DataAnnotations.Schema;

namespace Test1.Models
{
    public class ChiTietDangKy
    {
        public int MaDK { get; set; }
        public string MaHP { get; set; }

        // Navigation properties
        [ForeignKey("MaDK")]
        public DangKy DangKy { get; set; }

        [ForeignKey("MaHP")]
        public HocPhan HocPhan { get; set; }
    }
}