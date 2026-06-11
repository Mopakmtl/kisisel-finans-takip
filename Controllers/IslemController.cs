using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinansTakip.Data;
using FinansTakip.Models;

namespace FinansTakip.Controllers
{
    public class IslemController : Controller
    {
        private readonly AppDbContext _context;

        public IslemController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string tip, DateTime? baslangic, DateTime? bitis)
        {
            int? userId = HttpContext.Session.GetInt32("KullaniciId");
            if (userId == null) return RedirectToAction("Login", "Kullanici");

            var query = _context.Islemler
                .Include(i => i.Kategori)
                .Where(i => i.KullaniciId == userId);

            if (!string.IsNullOrEmpty(tip) && tip != "Hepsi")
                query = query.Where(i => i.Tip == tip);

            if (baslangic.HasValue)
                query = query.Where(i => i.Tarih >= baslangic.Value);

            if (bitis.HasValue)
                query = query.Where(i => i.Tarih <= bitis.Value);

            var islemler = await query.OrderByDescending(i => i.Tarih).ToListAsync();

            ViewBag.Tip = tip;
            ViewBag.Baslangic = baslangic;
            ViewBag.Bitis = bitis;
            return View(islemler);
        }

        public async Task<IActionResult> Create()
        {
            if (HttpContext.Session.GetInt32("KullaniciId") == null)
                return RedirectToAction("Login", "Kullanici");
            ViewBag.Kategoriler = await _context.Kategoriler.ToListAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Islem islem)
        {
            if (ModelState.IsValid)
            {
                int userId = HttpContext.Session.GetInt32("KullaniciId").Value;
                islem.KullaniciId = userId;
                islem.Tarih = DateTime.Now;

                _context.Islemler.Add(islem);

                var kullanici = await _context.Kullanicilar.FindAsync(userId);
                if (islem.Tip == "Gelir")
                    kullanici.Bakiye += islem.Tutar;
                else
                    kullanici.Bakiye -= islem.Tutar;

                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.Kategoriler = await _context.Kategoriler.ToListAsync();
            return View(islem);
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (HttpContext.Session.GetInt32("KullaniciId") == null)
                return RedirectToAction("Login", "Kullanici");

            var islem = await _context.Islemler.FindAsync(id);
            if (islem == null || islem.KullaniciId != HttpContext.Session.GetInt32("KullaniciId"))
                return NotFound();

            ViewBag.Kategoriler = await _context.Kategoriler.ToListAsync();
            return View(islem);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Islem islem)
        {
            if (id != islem.Id) return NotFound();

            var existing = await _context.Islemler.AsNoTracking()
                .FirstOrDefaultAsync(i => i.Id == id && i.KullaniciId == HttpContext.Session.GetInt32("KullaniciId"));
            if (existing == null) return NotFound();

            if (ModelState.IsValid)
            {
                var kullanici = await _context.Kullanicilar.FindAsync(existing.KullaniciId);

                if (existing.Tip == "Gelir")
                    kullanici.Bakiye -= existing.Tutar;
                else
                    kullanici.Bakiye += existing.Tutar;

                islem.KullaniciId = existing.KullaniciId;
                islem.Tarih = existing.Tarih;
                _context.Update(islem);

                if (islem.Tip == "Gelir")
                    kullanici.Bakiye += islem.Tutar;
                else
                    kullanici.Bakiye -= islem.Tutar;

                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.Kategoriler = await _context.Kategoriler.ToListAsync();
            return View(islem);
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (HttpContext.Session.GetInt32("KullaniciId") == null)
                return RedirectToAction("Login", "Kullanici");

            var islem = await _context.Islemler.FindAsync(id);
            if (islem == null || islem.KullaniciId != HttpContext.Session.GetInt32("KullaniciId"))
                return NotFound();

            var kullanici = await _context.Kullanicilar.FindAsync(islem.KullaniciId);
            if (islem.Tip == "Gelir")
                kullanici.Bakiye -= islem.Tutar;
            else
                kullanici.Bakiye += islem.Tutar;

            _context.Islemler.Remove(islem);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
