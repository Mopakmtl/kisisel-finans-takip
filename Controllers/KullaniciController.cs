using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinansTakip.Data;
using FinansTakip.Models;

namespace FinansTakip.Controllers
{
    public class KullaniciController : Controller
    {
        private readonly AppDbContext _context;

        public KullaniciController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Register()
        {
            if (HttpContext.Session.GetInt32("KullaniciId") != null)
                return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(Kullanici kullanici)
        {
            if (ModelState.IsValid)
            {
                if (await _context.Kullanicilar.AnyAsync(k => k.Email == kullanici.Email))
                {
                    ModelState.AddModelError("Email", "Bu email zaten kayıtlı");
                    return View(kullanici);
                }
                kullanici.Bakiye = 0;
                _context.Kullanicilar.Add(kullanici);
                await _context.SaveChangesAsync();
                HttpContext.Session.SetInt32("KullaniciId", kullanici.Id);
                HttpContext.Session.SetString("KullaniciAdi", kullanici.AdSoyad);
                return RedirectToAction("Index", "Home");
            }
            return View(kullanici);
        }

        public IActionResult Login()
        {
            if (HttpContext.Session.GetInt32("KullaniciId") != null)
                return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string sifre)
        {
            var kullanici = await _context.Kullanicilar
                .FirstOrDefaultAsync(k => k.Email == email && k.Sifre == sifre);
            if (kullanici == null)
            {
                ViewBag.Hata = "Email veya şifre hatalı";
                return View();
            }
            HttpContext.Session.SetInt32("KullaniciId", kullanici.Id);
            HttpContext.Session.SetString("KullaniciAdi", kullanici.AdSoyad);
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("KullaniciId");
            HttpContext.Session.Remove("KullaniciAdi");
            return RedirectToAction("Login");
        }
    }
}
