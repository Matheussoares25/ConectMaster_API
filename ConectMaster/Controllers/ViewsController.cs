using ConectMaster.Bancodedados;
using ConectMaster.DTOS;
using ConectMaster.Helpers;
using ConectMaster.Models.Financeiro;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ConectMaster.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ViewsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ViewsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            if (!User.TemPermissao("Visualizar views"))
                return Forbid();

            try
            {
                var items = await _context.Views
                    .Select(view => new ViewComGrupoDto
                    {
                        Id = view.Id,
                        Nome = view.Name,
                        NomeLimpo = view.Name.Replace("visual.", ""),
                        Grupo = view.GrupoView != null
                            ? view.GrupoView.NomeGrupo
                            : string.Empty
                    })
                    .ToListAsync();

                var viewsPorGrupo = items
                    .GroupBy(view => view.Grupo)
                    .Select(grupo => new
                    {
                        Grupo = grupo.Key,
                        Views = grupo.ToList()
                    });

                return Ok(viewsPorGrupo);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet("{usuarioId:int}")]
        public async Task<IActionResult> GetById(int usuarioId)
        {
            if (!User.TemPermissao("Visualizar views"))
                return Forbid();

            try
            {
                if (!await _context.Usuarios.AnyAsync(usuario => usuario.Id == usuarioId))
                    return NotFound(new { error = "Usuário não encontrado" });

                var items = await _context.UsuarioView
                    .Where(usuarioView => usuarioView.UsuarioId == usuarioId)
                    .Select(usuarioView => new ViewComGrupoDto
                    {
                        Id = usuarioView.View!.Id,
                        Nome = usuarioView.View.Name,
                        NomeLimpo = usuarioView.View.Name.Replace("visual.", ""),
                        Grupo = usuarioView.View.GrupoView != null
                            ? usuarioView.View.GrupoView.NomeGrupo
                            : string.Empty
                    })
                    .ToListAsync();

                var viewsPorGrupo = items
                    .GroupBy(view => view.Grupo)
                    .Select(grupo => new
                    {
                        Grupo = grupo.Key,
                        Views = grupo.ToList()
                    });

                return Ok(viewsPorGrupo);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
