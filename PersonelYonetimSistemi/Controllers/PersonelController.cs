using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonelYonetimSistemi.Data;
using PersonelYonetimSistemi.Models;

namespace PersonelYonetimSistemi.Controllers
{
    public class PersonelController : Controller
    {
        private readonly UygulamaDbContext _context;

        public PersonelController(UygulamaDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? arama, string? departman)
        {
            var sorgu = _context.Personeller.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(arama))
            {
                var aranan = arama.Trim().ToLowerInvariant();
                sorgu = sorgu.Where(p =>
                    p.Ad.ToLower().Contains(aranan) ||
                    p.Soyad.ToLower().Contains(aranan) ||
                    p.Email.ToLower().Contains(aranan) ||
                    p.Pozisyon.ToLower().Contains(aranan));
            }

            if (!string.IsNullOrWhiteSpace(departman))
            {
                sorgu = sorgu.Where(p => p.Departman == departman);
            }

            var departmanlar = await _context.Personeller
                .AsNoTracking()
                .Select(p => p.Departman)
                .Distinct()
                .OrderBy(d => d)
                .ToListAsync();

            var personeller = await sorgu
                .OrderBy(p => p.Ad)
                .ThenBy(p => p.Soyad)
                .ToListAsync();

            ViewBag.Arama = arama;
            ViewBag.Departman = departman;
            ViewBag.Departmanlar = departmanlar;

            return View(personeller);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var personel = await _context.Personeller
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);

            if (personel is null)
            {
                return NotFound();
            }

            return View(personel);
        }

        public IActionResult Create()
        {
            return View(new Personel { IseGirisTarihi = DateTime.Today });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Ad,Soyad,Email,Departman,Pozisyon,Maas,IseGirisTarihi")] Personel personel)
        {
            NormalizePersonel(personel);

            if (ModelState.IsValid && await EmailKullanimdaMiAsync(personel.Email))
            {
                ModelState.AddModelError(nameof(Personel.Email), "Bu e-posta adresi zaten başka bir personelde kayıtlı.");
            }

            if (!ModelState.IsValid)
            {
                return View(personel);
            }

            await _context.Personeller.AddAsync(personel);
            await _context.SaveChangesAsync();

            TempData["BasariMesaji"] = $"{personel.Ad} {personel.Soyad} başarıyla eklendi.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var personel = await _context.Personeller.FindAsync(id);
            if (personel is null)
            {
                return NotFound();
            }

            return View(personel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,Ad,Soyad,Email,Departman,Pozisyon,Maas,IseGirisTarihi")] Personel personel)
        {
            if (id != personel.Id)
            {
                return NotFound();
            }

            NormalizePersonel(personel);

            if (ModelState.IsValid && await EmailKullanimdaMiAsync(personel.Email, id))
            {
                ModelState.AddModelError(nameof(Personel.Email), "Bu e-posta adresi zaten başka bir personelde kayıtlı.");
            }

            if (!ModelState.IsValid)
            {
                return View(personel);
            }

            var mevcutPersonel = await _context.Personeller.FindAsync(id);
            if (mevcutPersonel is null)
            {
                return NotFound();
            }

            mevcutPersonel.Ad = personel.Ad;
            mevcutPersonel.Soyad = personel.Soyad;
            mevcutPersonel.Email = personel.Email;
            mevcutPersonel.Departman = personel.Departman;
            mevcutPersonel.Pozisyon = personel.Pozisyon;
            mevcutPersonel.Maas = personel.Maas;
            mevcutPersonel.IseGirisTarihi = personel.IseGirisTarihi;

            await _context.SaveChangesAsync();

            TempData["BasariMesaji"] = $"{mevcutPersonel.Ad} {mevcutPersonel.Soyad} bilgileri güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var personel = await _context.Personeller
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);

            if (personel is null)
            {
                return NotFound();
            }

            return View(personel);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var personel = await _context.Personeller.FindAsync(id);
            if (personel is null)
            {
                return NotFound();
            }

            _context.Personeller.Remove(personel);
            await _context.SaveChangesAsync();

            TempData["BasariMesaji"] = $"{personel.Ad} {personel.Soyad} kaydı silindi.";
            return RedirectToAction(nameof(Index));
        }

        private static void NormalizePersonel(Personel personel)
        {
            personel.Ad = personel.Ad.Trim();
            personel.Soyad = personel.Soyad.Trim();
            personel.Email = personel.Email.Trim();
            personel.Departman = personel.Departman.Trim();
            personel.Pozisyon = personel.Pozisyon.Trim();
        }

        private Task<bool> EmailKullanimdaMiAsync(string email, int? haricId = null)
        {
            var normalizeEmail = email.ToLowerInvariant();
            return _context.Personeller.AnyAsync(p =>
                p.Email.ToLower() == normalizeEmail &&
                (!haricId.HasValue || p.Id != haricId.Value));
        }
    }
}
