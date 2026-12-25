using BLM4581DersNotlari.Data;
using BLM4581DersNotlari.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BLM4581DersNotlari.Controllers
{
    public class NotlarController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public NotlarController(AppDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(int? dersId)
        {
            var query = _context.Notlar
                .Include(n => n.Ders)
                .Include(n => n.Kullanici)
                .AsQueryable();

            if (dersId.HasValue)
            {
                query = query.Where(n => n.DersId == dersId.Value);
            }

            ViewBag.Dersler = new SelectList(await _context.Dersler.ToListAsync(), "Id", "DersAdi", dersId);
            return View(await query.OrderByDescending(n => n.Id).ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var not = await _context.Notlar
                .Include(n => n.Ders)
                .Include(n => n.Kullanici)
                .Include(n => n.Yorumlar)
                    .ThenInclude(y => y.Kullanici)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (not == null) return NotFound();

            return View(not);
        }

        [Authorize]
        public IActionResult Create()
        {
            ViewData["DersId"] = new SelectList(_context.Dersler, "Id", "DersAdi");
            return View();
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Not not)
        {
            if (ModelState.IsValid)
            {
                not.KullaniciId = _userManager.GetUserId(User);
                _context.Add(not);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["DersId"] = new SelectList(_context.Dersler, "Id", "DersAdi", not.DersId);
            return View(not);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> YorumEkle(int notId, string icerik)
        {
            if (!string.IsNullOrWhiteSpace(icerik))
            {
                var yorum = new Yorum
                {
                    NotId = notId,
                    Icerik = icerik.Trim(),
                    KullaniciId = _userManager.GetUserId(User)
                };
                _context.Yorumlar.Add(yorum);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Details), new { id = notId });
        }
    }
}