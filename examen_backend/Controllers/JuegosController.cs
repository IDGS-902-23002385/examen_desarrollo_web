using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using examen_backend.Models;

namespace examen_backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JuegosController : Controller
    {
        private readonly TiendaDBContext _context;

        public JuegosController(TiendaDBContext context)
        {
            _context = context;
        }

        // GET: api/Juegos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Juego>>> GetJuegos()
        {
            return await _context.Juegos
                .Include(j => j.Categoria)
                .ToListAsync();
        }

        // GET: api/Juegos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Juego>> GetJuego(int id)
        {
            var juego = await _context.Juegos
                .Include(j => j.Categoria)
                .FirstOrDefaultAsync(m => m.id == id);

            if (juego == null)
            {
                return NotFound(new { mensaje = $"El juego con ID {id} no existe." });
            }

            return juego;
        }

        // POST: api/Juegos
        [HttpPost]
        public async Task<ActionResult<Juego>> CreateJuego([FromBody] Juego juego)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var existeCategoria = await _context.Categorias.AnyAsync(c => c.idCategoria == juego.idCategoria);
            if (!existeCategoria)
            {
                return BadRequest(new { mensaje = $"La categoria con ID {juego.idCategoria} no existe." });
            }

            _context.Juegos.Add(juego);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetJuego), new { id = juego.id }, juego);
        }

        // PUT: api/Juegos/5
        [HttpPut("{id}")]
        public async Task<IActionResult> EditJuego(int id, [FromBody] Juego juego)
        {
            if (id != juego.id)
            {
                return BadRequest(new { mensaje = "El ID de la URL no coincide con el ID del juego." });
            }

            var existeCategoria = await _context.Categorias.AnyAsync(c => c.idCategoria == juego.idCategoria);
            if (!existeCategoria)
            {
                return BadRequest(new { mensaje = $"La categoria con ID {juego.idCategoria} no existe." });
            }

            _context.Entry(juego).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!JuegoExists(id))
                {
                    return NotFound(new { mensaje = "El juego ya no existe." });
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/Juegos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteJuego(int id)
        {
            var juego = await _context.Juegos.FindAsync(id);
            if (juego == null)
            {
                return NotFound(new { mensaje = "El juego a eliminar no existe." });
            }

            _context.Juegos.Remove(juego);
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Juego eliminado con exito." });
        }

        private bool JuegoExists(int id)
        {
            return _context.Juegos.Any(e => e.id == id);
        }
    }
}