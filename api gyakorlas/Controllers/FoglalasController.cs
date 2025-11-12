using api;
using api_gyakorlas.Data;
using api_gyakorlas;
using api_gyakorlas.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FogadoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FoglalasokController : ControllerBase
    {
        private readonly AppDbContext _db;
        public FoglalasokController(AppDbContext db) { _db = db; }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _db.Foglalasok
                                .Include(f => f.Vendeg)
                                .Include(f => f.Szoba)
                                .ToListAsync();
            return Ok(list);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var item = await _db.Foglalasok
                                .Include(f => f.Vendeg)
                                .Include(f => f.Szoba)
                                .FirstOrDefaultAsync(f => f.fsorsz == id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] FoglalasDto dto)
        {
            // egyszerű validáció: vendég és szoba léte
            var vendeg = await _db.Vendegek.FindAsync(dto.vendeg);
            if (vendeg == null) return BadRequest($"Vendeg id {dto.vendeg} nem található.");

            var szoba = await _db.Szobak.FindAsync(dto.szoba);
            if (szoba == null) return BadRequest($"Szoba id {dto.szoba} nem található.");

            var model = new Foglalas
            {
                vendeg = dto.vendeg,
                szoba = dto.szoba,
                erk = dto.erk,
                tav = dto.tav,
                fo = dto.fo
            };

            _db.Foglalasok.Add(model);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = model.fsorsz }, model);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] FoglalasDto dto)
        {
            var model = await _db.Foglalasok.FindAsync(id);
            if (model == null) return NotFound();

            // ellenőrzés, hogy a hivatkozott entitások léteznek-e (opcionális)
            var vendeg = await _db.Vendegek.FindAsync(dto.vendeg);
            if (vendeg == null) return BadRequest($"Vendeg id {dto.vendeg} nem található.");

            var szoba = await _db.Szobak.FindAsync(dto.szoba);
            if (szoba == null) return BadRequest($"Szoba id {dto.szoba} nem található.");

            model.vendeg = dto.vendeg;
            model.szoba = dto.szoba;
            model.erk = dto.erk;
            model.tav = dto.tav;
            model.fo = dto.fo;

            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var model = await _db.Foglalasok.FindAsync(id);
            if (model == null) return NotFound();
            _db.Foglalasok.Remove(model);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }