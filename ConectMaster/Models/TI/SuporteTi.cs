using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ConectMaster.Models.TI
{
    public class SuporteTi
    {
        [Key]
        public int Id { get; set; }

        // Usuário cadastrado (opcional - pode ser usuário não logado)
        public int? idUsuario { get; set; }
        [ForeignKey("idUsuario")]
        public Usuarios? Usuario { get; set; }

        // Dados do solicitante (preenchidos pelo usuário no formulário público)
        [Required]
        [MaxLength(150)]
        public string Nome { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Telefone { get; set; }

        // Tipo de problema de acesso
        [Required]
        [MaxLength(50)]
        public string TipoProblema { get; set; } = "EsqueceuSenha"; // EsqueceuSenha, ContaBloqueada, NaoConsegueLogar, RedefinirAcesso, Outro

        [Required]
        [MaxLength(2000)]
        public string Descricao { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Status { get; set; } = "Aberto"; // Aberto, EmAndamento, Resolvido, Fechado

        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

        public DateTime? DataAtualizacao { get; set; }

        // Resposta da equipe de TI
        [MaxLength(2000)]
        public string? Resposta { get; set; }

        public int? RespondidoPorId { get; set; }
        [ForeignKey("RespondidoPorId")]
        public Usuarios? RespondidoPor { get; set; }

        public DateTime? DataResposta { get; set; }
    }
}