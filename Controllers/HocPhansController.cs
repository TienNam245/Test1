using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Test1.Data;
using Test1.Models;
using Newtonsoft.Json;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace Test1.Controllers
{
    public class HocPhansController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HocPhansController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: HocPhans
        public async Task<IActionResult> Index()
        {
            return View(await _context.HocPhans.ToListAsync());
        }

        // GET: HocPhans/DangKy/5
        public IActionResult DangKy(string id)
        {
            if (HttpContext.Session.GetString("MaSV") == null)
            {
                return RedirectToAction("Index", "Login");
            }

            var hocPhan = _context.HocPhans.Find(id);
            if (hocPhan == null)
            {
                return NotFound();
            }

            // Kiểm tra số lượng còn không - ĐÃ SỬA
            if (hocPhan.Soluong <= 0)
            {
                TempData["Error"] = "Học phần đã hết chỗ đăng ký";
                return RedirectToAction(nameof(Index));
            }

            // Lấy danh sách học phần đã đăng ký trong phiên hiện tại
            var dangKySession = HttpContext.Session.GetString("DangKyTam");
            List<HocPhan> cart = new List<HocPhan>();

            if (!string.IsNullOrEmpty(dangKySession))
            {
                cart = JsonConvert.DeserializeObject<List<HocPhan>>(dangKySession);
            }

            // Kiểm tra trùng
            if (cart.Any(h => h.MaHP == id))
            {
                TempData["Error"] = "Học phần đã có trong giỏ đăng ký";
                return RedirectToAction(nameof(Index));
            }

            // Thêm vào giỏ
            cart.Add(hocPhan);

            // Lưu lại session
            HttpContext.Session.SetString("DangKyTam", JsonConvert.SerializeObject(cart));

            return RedirectToAction("GioHang");
        }

        // GET: HocPhans/GioHang
        public IActionResult GioHang()
        {
            if (HttpContext.Session.GetString("MaSV") == null)
            {
                return RedirectToAction("Index", "Login");
            }

            var dangKySession = HttpContext.Session.GetString("DangKyTam");
            List<HocPhan> cart = new List<HocPhan>();

            if (!string.IsNullOrEmpty(dangKySession))
            {
                cart = JsonConvert.DeserializeObject<List<HocPhan>>(dangKySession);
            }

            // Lấy thông tin sinh viên
            var maSV = HttpContext.Session.GetString("MaSV");
            var sinhVien = _context.SinhViens
                .Include(s => s.NganhHoc)
                .FirstOrDefault(s => s.MaSV == maSV);

            ViewBag.SinhVien = sinhVien;
            return View(cart);
        }

        // GET: HocPhans/XoaKhoiGio/5
        public IActionResult XoaKhoiGio(string id)
        {
            var dangKySession = HttpContext.Session.GetString("DangKyTam");
            if (!string.IsNullOrEmpty(dangKySession))
            {
                var cart = JsonConvert.DeserializeObject<List<HocPhan>>(dangKySession);
                var item = cart.FirstOrDefault(h => h.MaHP == id);
                if (item != null)
                {
                    cart.Remove(item);
                    HttpContext.Session.SetString("DangKyTam", JsonConvert.SerializeObject(cart));
                }
            }
            return RedirectToAction("GioHang");
        }

        // POST: HocPhans/LuuDangKy
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult LuuDangKy()
        {
            if (HttpContext.Session.GetString("MaSV") == null)
            {
                return RedirectToAction("Index", "Login");
            }

            var dangKySession = HttpContext.Session.GetString("DangKyTam");
            if (string.IsNullOrEmpty(dangKySession))
            {
                TempData["Error"] = "Không có học phần nào để đăng ký";
                return RedirectToAction("GioHang");
            }

            var cart = JsonConvert.DeserializeObject<List<HocPhan>>(dangKySession);
            var maSV = HttpContext.Session.GetString("MaSV");

            // Tạo đăng ký mới
            var dangKy = new DangKy
            {
                NgayDK = DateTime.Now,
                MaSV = maSV
            };

            _context.DangKys.Add(dangKy);
            _context.SaveChanges();

            // Thêm chi tiết đăng ký và cập nhật số lượng
            foreach (var hp in cart)
            {
                var chiTiet = new ChiTietDangKy
                {
                    MaDK = dangKy.MaDK,
                    MaHP = hp.MaHP
                };
                _context.ChiTietDangKys.Add(chiTiet);

                // Giảm số lượng dự kiến (Câu 6) - ĐÃ SỬA
                var hocPhan = _context.HocPhans.Find(hp.MaHP);
                if (hocPhan != null && hocPhan.Soluong > 0)
                {
                    hocPhan.Soluong--;
                }
            }

            _context.SaveChanges();

            // Xóa giỏ hàng trong session
            HttpContext.Session.Remove("DangKyTam");

            TempData["Success"] = "Đăng ký học phần thành công!";
            return RedirectToAction("KetQuaDangKy", new { id = dangKy.MaDK });
        }

        // GET: HocPhans/KetQuaDangKy/5
        public IActionResult KetQuaDangKy(int id)
        {
            if (HttpContext.Session.GetString("MaSV") == null)
            {
                return RedirectToAction("Index", "Login");
            }

            var dangKy = _context.DangKys
                .Include(d => d.SinhVien)
                .Include(d => d.ChiTietDangKys)
                .ThenInclude(ct => ct.HocPhan)
                .FirstOrDefault(d => d.MaDK == id);

            if (dangKy == null)
            {
                return NotFound();
            }

            return View(dangKy);
        }
    }
}