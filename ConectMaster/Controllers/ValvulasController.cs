using ConectMaster.Bancodedados;
using ConectMaster.DTOS;
using ConectMaster.Helpers;
using ConectMaster.Models.Comercial;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ConectMaster.Controllers
{
    [ApiController]
    [Route("api/valvulas")]
    [Authorize]
    public class ValvulasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ValvulasController(AppDbContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ValvulaResponseDto>>> Get()
        {
            if (!User.TemPermissao("Visualizar válvulas"))
                return Forbid();

            var valvulas = await _context.Valvulas
                .AsNoTracking()
                .Where(v => v.FormularioRepresentantesId == null)
                .OrderByDescending(v => v.Id)
                .ToListAsync();

            var response = valvulas.Select(v => new ValvulaResponseDto
            {
                Id = v.Id,
                Registro = v.Registro,
                Produto = v.Produto,
                Quantidade = v.Quantidade
            });

            return Ok(response);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ValvulaResponseDto>> GetById(int id)
        {
            if (!User.TemPermissao("Visualizar válvulas"))
                return Forbid();

            var valvula = await _context.Valvulas
                .AsNoTracking()
                .FirstOrDefaultAsync(v => v.Id == id && v.FormularioRepresentantesId == null);

            if (valvula == null)
                return NotFound(new { error = "Válvula não encontrada." });

            var response = new ValvulaResponseDto
            {
                Id = valvula.Id,
                Registro = valvula.Registro,
                Produto = valvula.Produto,
                Quantidade = valvula.Quantidade
            };

            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<ValvulaResponseDto>> Post([FromBody] ValvulaDto dto)
        {
            if (!User.TemPermissao("Criar válvulas"))
                return Forbid();

            if (string.IsNullOrWhiteSpace(dto.Registro) || string.IsNullOrWhiteSpace(dto.Produto))
                return BadRequest(new { error = "Registro e Produto são obrigatórios." });

            var valvula = new Valvula
            {
                Registro = dto.Registro.Trim(),
                Produto = dto.Produto.Trim(),
                Quantidade = 0
            };

            _context.Valvulas.Add(valvula);
            await _context.SaveChangesAsync();

            var response = new ValvulaResponseDto
            {
                Id = valvula.Id,
                Registro = valvula.Registro,
                Produto = valvula.Produto,
                Quantidade = valvula.Quantidade
            };

            return CreatedAtAction(nameof(GetById), new { id = valvula.Id }, response);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Put(int id, [FromBody] ValvulaDto dto)
        {
            if (!User.TemPermissao("Editar válvulas"))
                return Forbid();

            var valvula = await _context.Valvulas
                .FirstOrDefaultAsync(v => v.Id == id && v.FormularioRepresentantesId == null);

            if (valvula == null)
                return NotFound(new { error = "Válvula não encontrada." });

            if (string.IsNullOrWhiteSpace(dto.Registro) || string.IsNullOrWhiteSpace(dto.Produto))
                return BadRequest(new { error = "Registro e Produto são obrigatórios." });

            valvula.Registro = dto.Registro.Trim();
            valvula.Produto = dto.Produto.Trim();
            valvula.Quantidade = 0;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Válvula atualizada com sucesso." });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (!User.TemPermissao("Apagar válvulas"))
                return Forbid();

            var valvula = await _context.Valvulas
                .FirstOrDefaultAsync(v => v.Id == id && v.FormularioRepresentantesId == null);

            if (valvula == null)
                return NotFound(new { error = "Válvula não encontrada." });

            _context.Valvulas.Remove(valvula);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Válvula removida com sucesso." });
        }
    }
}
