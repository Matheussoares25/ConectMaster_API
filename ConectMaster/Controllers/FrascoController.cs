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
    [Route("api/frascos")]
    [Authorize]
    public class FrascoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FrascoController(AppDbContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<FrascoResponseDto>>> Get()
        {
            if (!User.TemPermissao("Visualizar frascos"))
                return Forbid();

            var frascos = await _context.Frascos
                .AsNoTracking()
                .Where(f => f.FormularioRepresentantesId == null)
                .OrderByDescending(f => f.Id)
                .ToListAsync();

            var response = frascos.Select(f => new FrascoResponseDto
            {
                Id = f.Id,
                Registro = f.Registro,
                Produto = f.Produto,
                Quantidade = f.Quantidade
            });

            return Ok(response);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<FrascoResponseDto>> GetById(int id)
        {
            if (!User.TemPermissao("Visualizar frascos"))
                return Forbid();

            var frasco = await _context.Frascos
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.Id == id && f.FormularioRepresentantesId == null);

            if (frasco == null)
                return NotFound(new { error = "Frasco não encontrado." });

            var response = new FrascoResponseDto
            {
                Id = frasco.Id,
                Registro = frasco.Registro,
                Produto = frasco.Produto,
                Quantidade = frasco.Quantidade
            };

            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<FrascoResponseDto>> Post([FromBody] FrascoDto dto)
        {
            if (!User.TemPermissao("Criar frascos"))
                return Forbid();

            if (string.IsNullOrWhiteSpace(dto.Registro) || string.IsNullOrWhiteSpace(dto.Produto))
                return BadRequest(new { error = "Registro e Produto são obrigatórios." });

            var frasco = new Frasco
            {
                Registro = dto.Registro.Trim(),
                Produto = dto.Produto.Trim(),
                Quantidade = 0
            };

            _context.Frascos.Add(frasco);
            await _context.SaveChangesAsync();

            var response = new FrascoResponseDto
            {
                Id = frasco.Id,
                Registro = frasco.Registro,
                Produto = frasco.Produto,
                Quantidade = frasco.Quantidade
            };

            return CreatedAtAction(nameof(GetById), new { id = frasco.Id }, response);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Put(int id, [FromBody] FrascoDto dto)
        {
            if (!User.TemPermissao("Editar frascos"))
                return Forbid();

            var frasco = await _context.Frascos
                .FirstOrDefaultAsync(f => f.Id == id && f.FormularioRepresentantesId == null);

            if (frasco == null)
                return NotFound(new { error = "Frasco não encontrado." });

            if (string.IsNullOrWhiteSpace(dto.Registro) || string.IsNullOrWhiteSpace(dto.Produto))
                return BadRequest(new { error = "Registro e Produto são obrigatórios." });

            frasco.Registro = dto.Registro.Trim();
            frasco.Produto = dto.Produto.Trim();
            frasco.Quantidade = 0;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Frasco atualizado com sucesso." });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (!User.TemPermissao("Apagar frascos"))
                return Forbid();

            var frasco = await _context.Frascos
                .FirstOrDefaultAsync(f => f.Id == id && f.FormularioRepresentantesId == null);

            if (frasco == null)
                return NotFound(new { error = "Frasco não encontrado." });

            _context.Frascos.Remove(frasco);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Frasco removido com sucesso." });
        }
    }
}
