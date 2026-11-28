using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonelYonetimSistemi.Data;
using PersonelYonetimSistemi.Models;

namespace PersonelYonetimSistemi.Controllers
{
    public class HomeController : Controller
    {
        private readonly UygulamaDbContext _context;

        public HomeController(UygulamaDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var personeller = await _context.Personeller
                .AsNoTracking()
                .ToListAsync();

            var model = new DashboardViewModel
            {
                ToplamPersonel = personeller.Count,
                DepartmanSayisi = personeller.Select(p => p.Departman).Distinct().Count(),
                OrtalamaMaas = personeller.Count > 0 ? personeller.Average(p => p.Maas) : 0m
            };

            return View(model);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
