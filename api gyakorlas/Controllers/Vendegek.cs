using api;
using api_gyakorlas.Data;
using api_gyakorlas.DTOs;
using api_gyakorlas.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace api_gyakorlas.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VendegekController : ControllerBase
    {
        private readonly AppDbContext _db;
        public VendegekController(AppDbContext db) { _db = db; }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _db.Vendegek.ToListAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var item = await _db.Vendegek.FindAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] VendegDto dto)
        {
            var model = new Vendeg
            {
                vnev = dto.vnev,
                irsz = dto.irsz
            };
            _db.Vendegek.Add(model);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = model.vsorsz }, model);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] VendegDto dto)
        {
            var model = await _db.Vendegek.FindAsync(id);
            if (model == null) return NotFound();

            model.vnev = dto.vnev;
            model.irsz = dto.irsz;

            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var model = await _db.Vendegek.FindAsync(id);
            if (model == null) return NotFound();
            _db.Vendegek.Remove(model);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}