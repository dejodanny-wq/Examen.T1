using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using T1EXAMENDANNYJOYOORELLANA.Modelos;

namespace T1EXAMENDANNYJOYOORELLANA.Controllers
{
    
    [Route("api/[controller]")]
    [ApiController]
    public class CursosController : ControllerBase
    {
        // Ahora usamos ExamenContext
        private readonly ExamenContext _context;

        public CursosController(ExamenContext context)
        {
            _context = context;
        }

        // 1. GET: Listar todos (Sin filtros)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Curso>>> GetTodosLosCursos()
        {
            return await _context.Cursos
                                 .Include(c => c.NivelAcademico)
                                 .ToListAsync();
        }

        // 2. GET: Filtrar por Nivel
        [HttpGet("buscar")]
        public async Task<ActionResult<IEnumerable<Curso>>> GetCursosPorNivelPaginado(int nivelId)
        {


            var cursos = await _context.Cursos.Include(c=> c.NivelAcademico)
                                              .Where(c => c.NivelAcademicoId == nivelId)
                                              .ToListAsync();

            if (cursos == null || !cursos.Any())
            {
                return NotFound($"No se encontraron cursos para el nivel académico {nivelId}.");
            }


            return Ok(cursos);
        }

        // 3. POST: Crear Curso
        [HttpPost]
        public async Task<ActionResult<Curso>> CrearCurso(Curso curso)
        {
            // Validar que el nivel exista
            bool nivelExiste = await _context.NivelAcademico.AnyAsync(n => n.NivelAcademicoId == curso.NivelAcademicoId);
            if (!nivelExiste)
            {
                return BadRequest("El Nivel Académico ID proporcionado no existe.");
            }

            _context.Cursos.Add(curso);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTodosLosCursos), new { id = curso.CursoId }, curso);
        }

        // 4. PUT: Actualizar Curso
        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarCurso(int id, Curso curso)
        {
            if (id != curso.CursoId)
            {
                return BadRequest("El ID de la URL no coincide con el cuerpo de la petición.");
            }

            _context.Entry(curso).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Cursos.Any(e => e.CursoId == id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }
    }
}
