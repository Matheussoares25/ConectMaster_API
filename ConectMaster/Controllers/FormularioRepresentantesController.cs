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
    [Route("api/formularios-representantes")]
    [Authorize]
    public class FormularioRepresentantesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FormularioRepresentantesController(AppDbContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<FormularioRepresentantesResponseDto>>> Get()
        {
            if (!User.TemPermissao("Visualizar formulários representantes"))
                return Forbid();

            var formularios = await _context.FormulariosRepresentantes
                .Include(f => f.Valvulas)
                .Include(f => f.Frascos)
                .Include(f => f.CriadoPor)
                .AsNoTracking()
                .OrderByDescending(f => f.CriadoEm)
                .ToListAsync();

            var response = formularios.Select(f => new FormularioRepresentantesResponseDto
            {
                Id = f.Id,
                Vendedor = f.Vendedor,
                Data = f.Data,
                RazaoSocial = f.RazaoSocial,
                CodigoClienteCeros = f.CodigoClienteCeros,
                AosCuidadosDe = f.AosCuidadosDe,
                FormaEnvio = f.FormaEnvio,
                Observacoes = f.Observacoes,
                AcompanhaFrascos = f.AcompanhaFrascos,
                CriadoEm = f.CriadoEm,
                AtualizadoEm = f.AtualizadoEm,
                CriadoPorNome = f.CriadoPor?.Nome,
                Valvulas = f.Valvulas.Select(v => new ValvulaResponseDto
                {
                    Id = v.Id,
                    Registro = v.Registro,
                    Produto = v.Produto,
                    Quantidade = v.Quantidade
                }).ToList(),
                Frascos = f.Frascos.Select(fr => new FrascoResponseDto
                {
                    Id = fr.Id,
                    Registro = fr.Registro,
                    Produto = fr.Produto,
                    Quantidade = fr.Quantidade
                }).ToList()
            });

            return Ok(response);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<FormularioRepresentantesResponseDto>> GetById(int id)
        {
            if (!User.TemPermissao("Visualizar formulários representantes"))
                return Forbid();

            var formulario = await _context.FormulariosRepresentantes
                .Include(f => f.Valvulas)
                .Include(f => f.Frascos)
                .Include(f => f.CriadoPor)
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.Id == id);

            if (formulario == null)
                return NotFound(new { error = "Formulário não encontrado." });

            var response = new FormularioRepresentantesResponseDto
            {
                Id = formulario.Id,
                Vendedor = formulario.Vendedor,
                Data = formulario.Data,
                RazaoSocial = formulario.RazaoSocial,
                CodigoClienteCeros = formulario.CodigoClienteCeros,
                AosCuidadosDe = formulario.AosCuidadosDe,
                FormaEnvio = formulario.FormaEnvio,
                Observacoes = formulario.Observacoes,
                AcompanhaFrascos = formulario.AcompanhaFrascos,
                CriadoEm = formulario.CriadoEm,
                AtualizadoEm = formulario.AtualizadoEm,
                CriadoPorNome = formulario.CriadoPor?.Nome,
                Valvulas = formulario.Valvulas.Select(v => new ValvulaResponseDto
                {
                    Id = v.Id,
                    Registro = v.Registro,
                    Produto = v.Produto,
                    Quantidade = v.Quantidade
                }).ToList(),
                Frascos = formulario.Frascos.Select(fr => new FrascoResponseDto
                {
                    Id = fr.Id,
                    Registro = fr.Registro,
                    Produto = fr.Produto,
                    Quantidade = fr.Quantidade
                }).ToList()
            };

            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<FormularioRepresentantesResponseDto>> Post([FromBody] FormularioRepresentantesDto dto)
        {
            if (!User.TemPermissao("Criar formulários representantes"))
                return Forbid();

            if (dto.Valvulas == null || dto.Valvulas.Count == 0)
                return BadRequest(new { error = "Pelo menos uma válvula é obrigatória." });

            if (dto.AcompanhaFrascos && (dto.Frascos == null || dto.Frascos.Count == 0))
                return BadRequest(new { error = "Selecione pelo menos um frasco já que 'Acompanha frascos' é SIM." });

            var userId = User.GetId();
            var usuario = await _context.Usuarios.FindAsync(userId);
            if (usuario == null)
                return Unauthorized(new { error = "Usuário não encontrado." });

            var formulario = new FormularioRepresentantes
            {
                Vendedor = dto.Vendedor.Trim(),
                Data = dto.Data,
                RazaoSocial = dto.RazaoSocial.Trim(),
                CodigoClienteCeros = dto.CodigoClienteCeros.Trim(),
                AosCuidadosDe = dto.AosCuidadosDe.Trim(),
                FormaEnvio = dto.FormaEnvio.Trim(),
                Observacoes = dto.Observacoes.Trim(),
                AcompanhaFrascos = dto.AcompanhaFrascos,
                CriadoPorId = userId,
                CriadoEm = DateTime.UtcNow
            };

            foreach (var valvulaDto in dto.Valvulas)
            {
                formulario.Valvulas.Add(new Valvula
                {
                    Registro = valvulaDto.Registro.Trim(),
                    Produto = valvulaDto.Produto.Trim(),
                    Quantidade = valvulaDto.Quantidade
                });
            }

            if (dto.AcompanhaFrascos && dto.Frascos != null)
            {
                foreach (var frascoDto in dto.Frascos)
                {
                    formulario.Frascos.Add(new Frasco
                    {
                        Registro = frascoDto.Registro.Trim(),
                        Produto = frascoDto.Produto.Trim(),
                        Quantidade = frascoDto.Quantidade
                    });
                }
            }

            _context.FormulariosRepresentantes.Add(formulario);
            await _context.SaveChangesAsync();

            var response = new FormularioRepresentantesResponseDto
            {
                Id = formulario.Id,
                Vendedor = formulario.Vendedor,
                Data = formulario.Data,
                RazaoSocial = formulario.RazaoSocial,
                CodigoClienteCeros = formulario.CodigoClienteCeros,
                AosCuidadosDe = formulario.AosCuidadosDe,
                FormaEnvio = formulario.FormaEnvio,
                Observacoes = formulario.Observacoes,
                AcompanhaFrascos = formulario.AcompanhaFrascos,
                CriadoEm = formulario.CriadoEm,
                CriadoPorNome = usuario.Nome,
                Valvulas = formulario.Valvulas.Select(v => new ValvulaResponseDto
                {
                    Id = v.Id,
                    Registro = v.Registro,
                    Produto = v.Produto,
                    Quantidade = v.Quantidade
                }).ToList(),
                Frascos = formulario.Frascos.Select(fr => new FrascoResponseDto
                {
                    Id = fr.Id,
                    Registro = fr.Registro,
                    Produto = fr.Produto,
                    Quantidade = fr.Quantidade
                }).ToList()
            };

            return CreatedAtAction(nameof(GetById), new { id = formulario.Id }, response);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Put(int id, [FromBody] FormularioRepresentantesUpdateDto dto)
        {
            if (!User.TemPermissao("Editar formulários representantes"))
                return Forbid();

            var formulario = await _context.FormulariosRepresentantes
                .Include(f => f.Valvulas)
                .Include(f => f.Frascos)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (formulario == null)
                return NotFound(new { error = "Formulário não encontrado." });

            formulario.Vendedor = dto.Vendedor.Trim();
            formulario.Data = dto.Data;
            formulario.RazaoSocial = dto.RazaoSocial.Trim();
            formulario.CodigoClienteCeros = dto.CodigoClienteCeros.Trim();
            formulario.AosCuidadosDe = dto.AosCuidadosDe.Trim();
            formulario.FormaEnvio = dto.FormaEnvio.Trim();
            formulario.Observacoes = dto.Observacoes.Trim();
            formulario.AcompanhaFrascos = dto.AcompanhaFrascos;
            formulario.AtualizadoEm = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Formulário atualizado com sucesso." });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (!User.TemPermissao("Apagar formulários representantes"))
                return Forbid();

            var formulario = await _context.FormulariosRepresentantes
                .Include(f => f.Valvulas)
                .Include(f => f.Frascos)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (formulario == null)
                return NotFound(new { error = "Formulário não encontrado." });

            _context.FormulariosRepresentantes.Remove(formulario);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Formulário removido com sucesso." });
        }
    }
}
