using api_gyakorlas;
using api_gyakorlas.Data;
using api_gyakorlas.DTOs;
using api_gyakorlas.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace api_gyakorlas.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SzobakController : ControllerBase
    {
        private readonly AppDbContext _db;
        public SzobakController(AppDbContext db) { _db = db; }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _db.Szobak.ToListAsync();
            return Ok(list);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var item = await _db.Szobak.FindAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SzobaDto dto)
        {
            var model = new Szoba
            {
                sznev = dto.sznev,
                agy = dto.agy,
                potagy = dto.potagy
            };
            _db.Szobak.Add(model);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = model.szazon }, model);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] SzobaDto dto)
        {
            var model = await _db.Szobak.FindAsync(id);
            if (model == null) return NotFound();

            model.sznev = dto.sznev;
            model.agy = dto.agy;
            model.potagy = dto.potagy;

            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var model = await _db.Szobak.FindAsync(id);
            if (model == null) return NotFound();
            _db.Szobak.Remove(model);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}