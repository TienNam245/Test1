using Microsoft.AspNetCore.Mvc;
using Test1.Data;
using Test1.Models;
using Microsoft.EntityFrameworkCore;

namespace Test1.Controllers
{
    public class LoginController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LoginController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Login/
        public IActionResult Index()
        {
            // Nếu đã đăng nhập thì chuyển về trang chủ
            if (HttpContext.Session.GetString("MaSV") != null)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        // POST: /Login/Index
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(string MaSV)
        {
            if (string.IsNullOrEmpty(MaSV))
            {
                ViewBag.Error = "Vui lòng nhập mã sinh viên";
                return View();
            }

            var sinhVien = _context.SinhViens.Find(MaSV);
            if (sinhVien != null)
            {
                // Lưu thông tin vào Session
                HttpContext.Session.SetString("MaSV", sinhVien.MaSV);
                HttpContext.Session.SetString("HoTen", sinhVien.HoTen);

                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.Error = "Mã sinh viên không tồn tại";
                return View();
            }
        }

        // GET: /Login/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
    }
}