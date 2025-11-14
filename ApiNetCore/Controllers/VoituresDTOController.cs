using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiNetCore.Models;

namespace ApiNetCore.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VoituresDTOController : ControllerBase
    {
        private readonly TodoContext _context;

        public VoituresDTOController(TodoContext context)
        {
            _context = context;
        }

        // GET: api/VoituresDTO
        [HttpGet]
        public async Task<ActionResult<IEnumerable<VoitureDTO>>> GetVoitures()
        {
            return await _context.Voitures.Select(v => v.ToDTO()).ToListAsync();
        }

        // GET: api/VoituresDTO/5
        [HttpGet("{id}")]
        public async Task<ActionResult<VoitureDTO>> GetVoiture(int id)
        {
            var voiture = await _context.Voitures.FindAsync(id);

            if (voiture == null)
                return NotFound();

            return voiture.ToDTO();
        }

        // GET: api/VoituresDTO/search/{text}
        [HttpGet("search/{text}")]
        public async Task<ActionResult<IEnumerable<VoitureDTO>>> SearchVoitures(string text)
        {
            text = text.ToLower();

            return await _context.Voitures
                .Where(v =>
                    v.Marque.ToLower().Contains(text) ||
                    v.Modele.ToLower().Contains(text)
                )
                .Select(v => v.ToDTO()).ToListAsync();
        }
    }
}
