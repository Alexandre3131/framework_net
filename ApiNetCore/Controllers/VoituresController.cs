using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiNetCore.Models;

namespace ApiNetCore.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VoituresController : ControllerBase
    {
        private readonly TodoContext _context;

        public VoituresController(TodoContext context)
        {
            _context = context;
        }

        // GET: api/Voitures
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Voiture>>> GetVoitures()
        {
            return await _context.Voitures.ToListAsync();
        }

        // GET: api/Voitures/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Voiture>> GetVoiture(int id)
        {
            var voiture = await _context.Voitures.FindAsync(id);
            if (voiture == null)
                return NotFound();

            return voiture;
        }

        // POST: api/Voitures
        [HttpPost]
        public async Task<ActionResult<Voiture>> PostVoiture(Voiture voiture)
        {
            _context.Voitures.Add(voiture);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetVoiture), new { id = voiture.Id }, voiture);
        }

        // PUT: api/Voitures/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutVoiture(int id, Voiture voiture)
        {
            if (id != voiture.Id)
                return BadRequest();

            _context.Entry(voiture).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Voitures/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteVoiture(int id)
        {
            var voiture = await _context.Voitures.FindAsync(id);
            if (voiture == null)
                return NotFound();

            _context.Voitures.Remove(voiture);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
