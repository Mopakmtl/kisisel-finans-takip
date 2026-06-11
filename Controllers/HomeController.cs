using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinansTakip.Data;
using FinansTakip.Models;

namespace FinansTakip.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            int? userId = HttpContext.Session.GetInt32("KullaniciId");
            if (userId == null)
                return View();

            var kullanici = await _context.Kullanicilar.FindAsync(userId);
            var sonIslemler = await _context.Islemler
                .Include(i => i.Kategori)
                .Where(i => i.KullaniciId == userId)
                .OrderByDescending(i => i.Tarih)
                .Take(10)
                .ToListAsync();

            ViewBag.Kullanici = kullanici;
            return View(sonIslemler);
        }
    }
}
