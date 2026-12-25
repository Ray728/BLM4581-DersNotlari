using BLM4581DersNotlari.Data;
using BLM4581DersNotlari.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BLM4581DersNotlari.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotlarApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public NotlarApiController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/NotlarApi
        [HttpGet]
        public async Task<IActionResult> GetNotlar()
        {
            var notlar = await _context.Notlar
                .Include(n => n.Ders)
                .Select(n => new
                {
                    n.Id,
                    n.Baslik,
                    n.Aciklama,
                    n.KaynakLinki,
                    n.DersId,
                    DersKodu = n.Ders != null ? n.Ders.DersKodu : "",
                    DersAdi = n.Ders != null ? n.Ders.DersAdi : ""
                })
                .ToListAsync();

            return Ok(notlar);
        }

        // GET: api/NotlarApi/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetNot(int id)
        {
            var not = await _context.Notlar
                .Include(n => n.Ders)
                .Where(n => n.Id == id)
                .Select(n => new
                {
                    n.Id,
                    n.Baslik,
                    n.Aciklama,
                    n.KaynakLinki,
                    n.DersId,
                    DersKodu = n.Ders != null ? n.Ders.DersKodu : "",
                    DersAdi = n.Ders != null ? n.Ders.DersAdi : ""
                })
                .FirstOrDefaultAsync();

            if (not == null) return NotFound();
            return Ok(not);
        }

        // POST: api/NotlarApi
        [HttpPost]
        public async Task<IActionResult> CreateNot([FromBody] Not not)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var dersVarMi = await _context.Dersler.AnyAsync(d => d.Id == not.DersId);
            if (!dersVarMi) return BadRequest("Geçersiz DersId.");

            _context.Notlar.Add(not);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetNot), new { id = not.Id }, new
            {
                not.Id,
                not.Baslik,
                not.Aciklama,
                not.KaynakLinki,
                not.DersId
            });
        }

        // PUT: api/NotlarApi/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateNot(int id, [FromBody] Not guncelNot)
        {
            if (id != guncelNot.Id) return BadRequest("ID eşleşmiyor.");

            var mevcutNot = await _context.Notlar.FindAsync(id);
            if (mevcutNot == null) return NotFound();

            mevcutNot.Baslik = guncelNot.Baslik;
            mevcutNot.Aciklama = guncelNot.Aciklama;
            mevcutNot.KaynakLinki = guncelNot.KaynakLinki;
            mevcutNot.DersId = guncelNot.DersId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/NotlarApi/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNot(int id)
        {
            var not = await _context.Notlar.FindAsync(id);
            if (not == null) return NotFound();

            _context.Notlar.Remove(not);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}