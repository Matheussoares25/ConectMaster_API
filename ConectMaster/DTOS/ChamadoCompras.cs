using System.ComponentModel.DataAnnotations;

namespace ConectMaster.DTOS
{
    public class ChamadoComprasDTO
    {
        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = string.Empty;
    }

    public class ChamadoComprasCriacaoDto
    {
        [Required]
        [MaxLength(150)]
        public string Titulo { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Descricao { get; set; }

        [MaxLength(50)]
        public string Categoria { get; set; } = string.Empty;

        public int Prioridade { get; set; } = 1;

        public string Setor { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "Aberto";

        [Required, EmailAddress, MaxLength(150)]
        public string Email { get; set; } = string.Empty;

    }

    public sealed class ChamadoComprasManifestacaoDto
    {
        [Required]
        [MaxLength(2000)]
        public string Manifestacao { get; set; } = string.Empty;
    }

    public sealed class ChamadoComprasContestacaoDto
    {
        [Required]
        [MaxLength(2000)]
        public string Contestacao { get; set; } = string.Empty;
    }

    public sealed class ChamadoComprasResponse
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public string Categoria { get; set; } = string.Empty;
        public int Prioridade { get; set; }
        public string Setor { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public bool Aprovado { get; set; }
        public bool standby { get; set; }
        public string? Manifestacao { get; set; }
        public string? Contestacao { get; set; }
        public DateTime? DataAprovacao { get; set; }
        public DateTime DataAbertura { get; set; }
        public DateTime? DataAlteracao { get; set; }
        public DateTime? DataFechamento { get; set; }
        public UsuarioResponse? Usuario { get; set; }
        public List<AnexoChamadoComprasResponse> Arquivos { get; set; } = new();
    }

    public sealed class AnexoChamadoComprasResponse
    {
        public int Id { get; set; }
        public string NomeOriginal { get; set; } = string.Empty;
        public DateTime DataUpload { get; set; }
        public string RotaDownload { get; set; } = string.Empty;
    }
}

