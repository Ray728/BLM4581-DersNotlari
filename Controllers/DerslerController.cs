using BLM4581DersNotlari.Data;
using BLM4581DersNotlari.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BLM4581DersNotlari.Controllers
{
    public class DerslerController : Controller
    {
        private readonly AppDbContext _context;

        public DerslerController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Dersler (доступно всем)
        public async Task<IActionResult> Index()
        {
            var dersler = await _context.Dersler
                .Include(d => d.Notlar)
                .OrderBy(d => d.DersKodu)
                .ToListAsync();

            return View(dersler);
        }

        // GET: Dersler/Create (только Admin)
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Dersler/Create (только Admin)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Ders ders)
        {
            if (!ModelState.IsValid)
            {
                return View(ders);
            }

            _context.Dersler.Add(ders);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // POST: Dersler/Delete/5 (только Admin)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var ders = await _context.Dersler.FindAsync(id);
            if (ders != null)
            {
                _context.Dersler.Remove(ders);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}