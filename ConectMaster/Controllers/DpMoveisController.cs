using ConectMaster.Bancodedados;
using ConectMaster.DTOS;
using ConectMaster.Helpers;
using ConectMaster.Models.TI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace ConectMaster.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DpMoveisController : ControllerBase
    {
        private const int MaxFileSize = 10 * 1024 * 1024;

        private readonly AppDbContext _context;
       

        public DpMoveisController(AppDbContext context) => _context = context;

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            if (!User.TemPermissao("Visualizar DpMoveis"))
                return Forbid();

            var registros = await _context.DpMoveis
                .AsNoTracking()
                .OrderBy(item => item.DepartamentoCadastro != null ? item.DepartamentoCadastro.Nome : item.Departamento)
                .ThenBy(item => item.Responsavel)
                .Select(item => new
                {
                    item.Id,
                    item.DepartamentoId,
                    DepartamentoNome = item.DepartamentoCadastro != null ? item.DepartamentoCadastro.Nome : item.Departamento,
                    item.Aparelho,
                    item.Responsavel,
                    item.Contato,
                    item.DataDoTermo,
                    item.NomeArquivoTermo,
                    PossuiTermoPdf = item.ConteudoTermoPdf != null && item.ConteudoTermoPdf.Length > 0
                })
                .ToListAsync();

            return Ok(registros);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (!User.TemPermissao("Visualizar DpMoveis"))
                return Forbid();

            var registro = await _context.DpMoveis
                .AsNoTracking()
                .Where(item => item.Id == id)
                .Select(item => new
                {
                    item.Id,
                    item.DepartamentoId,
                    DepartamentoNome = item.DepartamentoCadastro != null ? item.DepartamentoCadastro.Nome : item.Departamento,
                    item.Aparelho,
                    item.Responsavel,
                    item.Contato,
                    item.NomeArquivoTermo,
                    PossuiTermoPdf = item.ConteudoTermoPdf != null && item.ConteudoTermoPdf.Length > 0
                })
                .FirstOrDefaultAsync();

            return registro == null ? NotFound() : Ok(registro);
        }

        [HttpGet("{id:int}/termo")]
        public async Task<IActionResult> DownloadTermo(int id)
        {
            if (!User.TemPermissao("Visualizar DpMoveis"))
                return Forbid();

            var registro = await _context.DpMoveis
                .AsNoTracking()
                .Where(item => item.Id == id)
                .Select(item => new { item.ConteudoTermoPdf, item.NomeArquivoTermo })
                .FirstOrDefaultAsync();

            if (registro == null)
                return NotFound();

            if (registro.ConteudoTermoPdf == null || registro.ConteudoTermoPdf.Length == 0)
                return NotFound(new { error = "Este cadastro não possui um termo PDF." });

            return File(registro.ConteudoTermoPdf, "application/pdf", registro.NomeArquivoTermo ?? "termo.pdf");
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(MaxFileSize + 64 * 1024)]
        [RequestFormLimits(MultipartBodyLengthLimit = MaxFileSize + 64 * 1024)]
        public async Task<IActionResult> Post([FromForm] DpMoveisCreateDto dto)
        {
            if (!User.TemPermissao("Criar DpMoveis"))
                return Forbid();

            if (dto.DepartamentoId <= 0 ||
                string.IsNullOrWhiteSpace(dto.Aparelho) ||
                string.IsNullOrWhiteSpace(dto.Responsavel))
                return BadRequest(new { error = "Departamento, aparelho e responsável são obrigatórios." });

            var departamentoRegistro = await _context.Departamentos
                .FirstOrDefaultAsync(item => item.Id == dto.DepartamentoId);
            if (departamentoRegistro == null)
                return BadRequest(new { error = "O departamento informado não existe." });

            if (dto.Aparelho.Trim().Length > 150 || dto.Responsavel.Trim().Length > 100 || dto.Contato?.Trim().Length > 150)
                return BadRequest(new { error = "Um ou mais campos excedem o tamanho permitido." });

            if (dto.TermoPdf == null || dto.TermoPdf.Length == 0)
                return BadRequest(new { error = "Anexe o termo em formato PDF." });

            if (dto.TermoPdf.Length > MaxFileSize)
                return BadRequest(new { error = "O PDF deve ter no máximo 10 MB." });

            if (!string.Equals(Path.GetExtension(dto.TermoPdf.FileName), ".pdf", StringComparison.OrdinalIgnoreCase))
                return BadRequest(new { error = "O arquivo anexado deve ter extensão PDF." });

            var nomeArquivo = Path.GetFileName(dto.TermoPdf.FileName.Replace('\\', '/'));
            if (nomeArquivo.Length > 255)
                return BadRequest(new { error = "O nome do arquivo deve ter no máximo 255 caracteres." });

            await using var memoryStream = new MemoryStream((int)dto.TermoPdf.Length);
            await dto.TermoPdf.CopyToAsync(memoryStream);
            var conteudo = memoryStream.ToArray();

            if (conteudo.Length < 5 || Encoding.ASCII.GetString(conteudo, 0, 5) != "%PDF-")
                return BadRequest(new { error = "O conteúdo do arquivo não é um PDF válido." });

            var registro = new DpMoveis
            {
                Departamento = departamentoRegistro.Nome,
                DepartamentoId = departamentoRegistro.Id,
                Aparelho = dto.Aparelho.Trim(),
                Responsavel = dto.Responsavel.Trim(),
                Contato = string.IsNullOrWhiteSpace(dto.Contato) ? null : dto.Contato.Trim(),
                DataDoTermo = dto.DataDoTermo,
                NomeArquivoTermo = nomeArquivo,
                ConteudoTermoPdf = conteudo
            };

            _context.DpMoveis.Add(registro);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = registro.Id }, new
            {
                registro.Id,
                registro.DepartamentoId,
                DepartamentoNome = departamentoRegistro.Nome,
                registro.Aparelho,
                registro.Responsavel,
                registro.Contato,
                registro.DataDoTermo,
                registro.NomeArquivoTermo,
                PossuiTermoPdf = true
            });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Put(int id, [FromBody] DpMoveis request)
        {
            if (!User.TemPermissao("Editar DpMoveis"))
                return Forbid();

            var registro = await _context.DpMoveis.FirstOrDefaultAsync(item => item.Id == id);
            if (registro == null)
                return NotFound();

            if (!request.DepartamentoId.HasValue || request.DepartamentoId.Value <= 0)
                return BadRequest(new { error = "Selecione um departamento válido." });

            var departamento = await _context.Departamentos
                .FirstOrDefaultAsync(item => item.Id == request.DepartamentoId.Value);
            if (departamento == null)
                return BadRequest(new { error = "O departamento informado não existe." });

            registro.DepartamentoId = departamento.Id;
            registro.DepartamentoCadastro = departamento;
            registro.Departamento = departamento.Nome;
            registro.Aparelho = request.Aparelho.Trim();
            registro.Responsavel = request.Responsavel.Trim();
            registro.Contato = string.IsNullOrWhiteSpace(request.Contato) ? null : request.Contato.Trim();
            registro.DataDoTermo = request.DataDoTermo;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (!User.TemPermissao("Apagar DpMoveis"))
                return Forbid();

            var registro = await _context.DpMoveis.FirstOrDefaultAsync(item => item.Id == id);
            if (registro == null)
                return NotFound();

            _context.DpMoveis.Remove(registro);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
