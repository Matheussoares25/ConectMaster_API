using System.ComponentModel.DataAnnotations;

namespace ConectMaster.DTOS
{
    // Público - usado no formulário "Solicitar ajuda de acesso" (sem autenticação)
    public class SuporteTiCriacaoDto
    {
        [Required]
        [MaxLength(150)]
        public string Nome { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Telefone { get; set; }

        [Required]
        [MaxLength(50)]
        public string TipoProblema { get; set; } = "EsqueceuSenha"; // EsqueceuSenha, ContaBloqueada, NaoConsegueLogar, RedefinirAcesso, Outro

        [Required]
        [MaxLength(2000)]
        public string Descricao { get; set; } = string.Empty;
    }

    // Resposta padrão da API
    public sealed class SuporteTiResponse
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Telefone { get; set; }
        public string TipoProblema { get; set; } = string.Empty;
        public string TipoProblemaNome { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime DataCriacao { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string? Resposta { get; set; }
        public int? RespondidoPorId { get; set; }
        public string? RespondidoPorNome { get; set; }
        public DateTime? DataResposta { get; set; }
        public UsuarioResponse? Usuario { get; set; }
    }

    // Para TI responder/atualizar o chamado de acesso
    public class SuporteTiResponderDto
    {
        [Required]
        [MaxLength(2000)]
        public string Resposta { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Status { get; set; } = "Resolvido"; // EmAndamento, Resolvido, Fechado
    }

    // Para alterar apenas o status
    public class SuporteTiStatusDto
    {
        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = string.Empty;
    }
}