using ConectMaster.Bancodedados;
using ConectMaster.DTOS;
using ConectMaster.Helpers;
using ConectMaster.Models;
using ConectMaster.Models.Financeiro;
using ConectMaster.Models.TI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ConectMaster.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SuporteTiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SuporteTiController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Cria uma nova solicitação de ajuda de acesso (público - usado na tela de login)
        /// </summary>
        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult<SuporteTiResponse>> CriarSolicitacao(SuporteTiCriacaoDto dto)
        {
            try
            {
                var agora = DateTime.UtcNow;

                var suporte = new SuporteTi
                {
                    Nome = dto.Nome,
                    Email = dto.Email,
                    Telefone = dto.Telefone,
                    TipoProblema = dto.TipoProblema,
                    Descricao = dto.Descricao,
                    Status = "Aberto",
                    DataCriacao = agora
                };

                _context.SuporteTi.Add(suporte);
                await _context.SaveChangesAsync();

                // Envia e-mail de confirmação (não bloqueia a resposta, mas tenta enviar)
                try
                {
                    await Helpers.EmailHelper.EnviarConfirmacaoSuporteAsync(
                        destinatario: dto.Email,
                        nome: dto.Nome,
                        protocolo: suporte.Id,
                        tipoProblema: dto.TipoProblema,
                        descricao: dto.Descricao
                    );
                }
                catch
                {
                    // Falha no e-mail não deve impedir o cadastro do suporte
                }

                // Log de auditoria
                try
                {
                    _context.LogsAuditoria.Add(new LogAuditoria
                    {
                        UsuarioId = 0, // Usuário não autenticado
                        UsuarioName = dto.Nome,
                        Acao = "Criar",
                        Entidade = "SuporteTi",
                        EntidadeId = suporte.Id,
                        Detalhes = System.Text.Json.JsonSerializer.Serialize(dto)
                    });
                    await _context.SaveChangesAsync();
                }
                catch { }

                return CreatedAtAction(nameof(Get), new { id = suporte.Id }, MapToResponse(suporte));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Lista todas as solicitações de ajuda de acesso (requer autenticação e permissão)
        /// </summary>
        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<SuporteTiResponse>>> Get()
        {
            if (!User.TemPermissao("Visualizar suporte ti"))
                return Forbid();

            var solicitacoes = await _context.SuporteTi
                .Include(s => s.Usuario)
                .Include(s => s.RespondidoPor)
                .OrderByDescending(s => s.DataCriacao)
                .Select(s => MapToResponse(s))
                .ToListAsync();

            return Ok(solicitacoes);
        }

        /// <summary>
        /// Obtém uma solicitação específica
        /// </summary>
        [HttpGet("{id:int}")]
        [Authorize]
        public async Task<ActionResult<SuporteTiResponse>> Get(int id)
        {
            var suporte = await _context.SuporteTi
                .Include(s => s.Usuario)
                .Include(s => s.RespondidoPor)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (suporte == null) return NotFound();

            if (!User.TemPermissao("Visualizar suporte ti")) return Forbid();

            return Ok(MapToResponse(suporte));
        }

        /// <summary>
        /// TI responde à solicitação de acesso
        /// </summary>
        [HttpPut("{id:int}/responder")]
        [Authorize]
        public async Task<IActionResult> Responder(int id, SuporteTiResponderDto dto)
        {
            if (!User.TemPermissao("Responder suporte ti"))
                return Forbid();

            try
            {
                var suporte = await _context.SuporteTi.FirstOrDefaultAsync(s => s.Id == id);
                if (suporte == null) return NotFound();

                var statusAnterior = suporte.Status;

                suporte.Resposta = dto.Resposta;
                suporte.Status = dto.Status;
                suporte.DataAtualizacao = DateTime.UtcNow;
                suporte.RespondidoPorId = User.GetId();
                suporte.DataResposta = DateTime.UtcNow;

                _context.SuporteTi.Update(suporte);
                await _context.SaveChangesAsync();

                // Envia e-mail de resposta ao solicitante
                try
                {
                    await Helpers.EmailHelper.EnviarRespostaSuporteAsync(
                        destinatario: suporte.Email,
                        nome: suporte.Nome,
                        protocolo: suporte.Id,
                        resposta: dto.Resposta,
                        status: dto.Status,
                        respondidoPor: User.GetName()
                    );
                }
                catch
                {
                    // Falha no e-mail não impede a resposta
                }

                // Log de auditoria
                try
                {
                    _context.LogsAuditoria.Add(new LogAuditoria
                    {
                        UsuarioId = User.GetId(),
                        UsuarioName = User.GetName(),
                        Acao = "Responder",
                        Entidade = "SuporteTi",
                        EntidadeId = suporte.Id,
                        Detalhes = System.Text.Json.JsonSerializer.Serialize(new
                        {
                            usuario = User.GetName(),
                            StatusAnterior = statusAnterior,
                            StatusNovo = dto.Status,
                            Resposta = dto.Resposta
                        })
                    });
                    await _context.SaveChangesAsync();
                }
                catch { }

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Altera apenas o status da solicitação
        /// </summary>
        [HttpPatch("{id:int}/status")]
        [Authorize]
        public async Task<IActionResult> AlterarStatus(int id, SuporteTiStatusDto dto)
        {
            if (!User.TemPermissao("Editar suporte ti"))
                return Forbid();

            try
            {
                var suporte = await _context.SuporteTi.FirstOrDefaultAsync(s => s.Id == id);
                if (suporte == null) return NotFound();

                var statusAnterior = suporte.Status;

                suporte.Status = dto.Status;
                suporte.DataAtualizacao = DateTime.UtcNow;

                _context.SuporteTi.Update(suporte);
                await _context.SaveChangesAsync();

                // Envia e-mail de aviso de mudança de status
                try
                {
                    await Helpers.EmailHelper.EnviarAlteracaoStatusSuporteAsync(
                        destinatario: suporte.Email,
                        nome: suporte.Nome,
                        protocolo: suporte.Id,
                        statusAnterior: statusAnterior,
                        statusNovo: dto.Status
                    );
                }
                catch
                {
                    // Falha no e-mail não impede a alteração de status
                }

                // Log de auditoria
                try
                {
                    _context.LogsAuditoria.Add(new LogAuditoria
                    {
                        UsuarioId = User.GetId(),
                        UsuarioName = User.GetName(),
                        Acao = "AlterarStatus",
                        Entidade = "SuporteTi",
                        EntidadeId = suporte.Id,
                        Detalhes = System.Text.Json.JsonSerializer.Serialize(new
                        {
                            usuario = User.GetName(),
                            Antes = statusAnterior,
                            Depois = dto.Status
                        })
                    });
                    await _context.SaveChangesAsync();
                }
                catch { }

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Exclui uma solicitação (apenas Admin)
        /// </summary>
        [HttpDelete("{id:int}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            if (!User.TemPermissao("Apagar suporte ti"))
                return Forbid();

            try
            {
                var item = await _context.SuporteTi.FindAsync(id);
                if (item == null) return NotFound();

                var detalhes = System.Text.Json.JsonSerializer.Serialize(item);

                _context.SuporteTi.Remove(item);
                await _context.SaveChangesAsync();

                try
                {
                    _context.LogsAuditoria.Add(new LogAuditoria
                    {
                        UsuarioId = User.GetId(),
                        UsuarioName = User.GetName(),
                        Acao = "Excluir",
                        Entidade = "SuporteTi",
                        EntidadeId = item.Id,
                        Detalhes = detalhes
                    });
                    await _context.SaveChangesAsync();
                }
                catch { }

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        private static SuporteTiResponse MapToResponse(SuporteTi s)
        {
            return new SuporteTiResponse
            {
                Id = s.Id,
                Nome = s.Nome,
                Email = s.Email,
                Telefone = s.Telefone,
                TipoProblema = s.TipoProblema,
                TipoProblemaNome = s.TipoProblema switch
                {
                    "EsqueceuSenha" => "Esqueceu a senha",
                    "ContaBloqueada" => "Conta bloqueada",
                    "NaoConsegueLogar" => "Não consegue logar",
                    "RedefinirAcesso" => "Redefinir acesso",
                    "Outro" => "Outro",
                    _ => s.TipoProblema
                },
                Descricao = s.Descricao,
                Status = s.Status,
                DataCriacao = s.DataCriacao,
                DataAtualizacao = s.DataAtualizacao,
                Resposta = s.Resposta,
                RespondidoPorId = s.RespondidoPorId,
                RespondidoPorNome = s.RespondidoPor?.Nome,
                DataResposta = s.DataResposta,
                Usuario = s.Usuario == null ? null : new UsuarioResponse
                {
                    Id = s.Usuario.Id,
                    Nome = s.Usuario.Nome,
                    Email = s.Usuario.Email,
                    DepartamentoNome = s.Usuario.Departamento?.Nome
                }
            };
        }
    }
}