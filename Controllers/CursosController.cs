using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DSW1_T1_YAULI_MISCO_PAUL.Data;
using DSW1_T1_YAULI_MISCO_PAUL.Models;

namespace DSW1_T1_YAULI_MISCO_PAUL.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CursosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CursosController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Curso>>> ListarCursos()
        {
            var cursos = await _context.Cursos
                .Include(c => c.NivelAcademico)
                .ToListAsync();

            return Ok(cursos);
        }

        [HttpGet("nivel/{nivelAcademicoId}")]
        public async Task<ActionResult<IEnumerable<Curso>>> ListarCursosPorNivel(int nivelAcademicoId)
        {
            var cursos = await _context.Cursos
                .Where(c => c.NivelAcademicoId == nivelAcademicoId)
                .Include(c => c.NivelAcademico)
                .ToListAsync();

            return Ok(cursos);
        }

        [HttpPost]
        public async Task<ActionResult<Curso>> CrearCurso([FromBody] Curso curso)
        {
            _context.Cursos.Add(curso);
            await _context.SaveChangesAsync();

            return Created($"/api/Cursos/{curso.CursoId}", curso);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarCurso(int id, [FromBody] Curso curso)
        {
            if (id != curso.CursoId)
            {
                return BadRequest("El id del curso no coincide.");
            }

            var existente = await _context.Cursos.FindAsync(id);
            if (existente == null)
            {
                return NotFound();
            }

            existente.CodigoCurso = curso.CodigoCurso;
            existente.NombreCurso = curso.NombreCurso;
            existente.Creditos = curso.Creditos;
            existente.HorasSemanales = curso.HorasSemanales;
            existente.NivelAcademicoId = curso.NivelAcademicoId;

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
