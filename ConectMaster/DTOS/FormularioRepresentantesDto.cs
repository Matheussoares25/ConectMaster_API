using System.ComponentModel.DataAnnotations;

namespace ConectMaster.DTOS
{
    public class FormularioRepresentantesDto
    {
        [Required]
        [MaxLength(150)]
        public string Vendedor { get; set; } = string.Empty;

        [Required]
        public DateTime Data { get; set; }

        [Required]
        [MaxLength(250)]
        public string RazaoSocial { get; set; } = string.Empty;

        [Required]
        public string CodigoClienteCeros { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string AosCuidadosDe { get; set; } = string.Empty;

        [Required]
        public string FormaEnvio { get; set; } = string.Empty;

        [Required]
        [MaxLength(1000)]
        public string Observacoes { get; set; } = string.Empty;

        [Required]
        public bool AcompanhaFrascos { get; set; }

        [Required]
        public List<ValvulaDto> Valvulas { get; set; } = new List<ValvulaDto>();

        public List<FrascoDto> Frascos { get; set; } = new List<FrascoDto>();
    }

    public class FormularioRepresentantesResponseDto
    {
        public int Id { get; set; }
        public string Vendedor { get; set; } = string.Empty;
        public DateTime Data { get; set; }
        public string RazaoSocial { get; set; } = string.Empty;
        public string CodigoClienteCeros { get; set; } = string.Empty;
        public string AosCuidadosDe { get; set; } = string.Empty;
        public string FormaEnvio { get; set; } = string.Empty;
        public string Observacoes { get; set; } = string.Empty;
        public bool AcompanhaFrascos { get; set; }
        public DateTime CriadoEm { get; set; }
        public DateTime? AtualizadoEm { get; set; }
        public string? CriadoPorNome { get; set; }
        public List<ValvulaResponseDto> Valvulas { get; set; } = new List<ValvulaResponseDto>();
        public List<FrascoResponseDto> Frascos { get; set; } = new List<FrascoResponseDto>();
    }

    public class FormularioRepresentantesUpdateDto
    {
        [Required]
        [MaxLength(150)]
        public string Vendedor { get; set; } = string.Empty;

        [Required]
        public DateTime Data { get; set; }

        [Required]
        [MaxLength(250)]
        public string RazaoSocial { get; set; } = string.Empty;

        [Required]
        public string CodigoClienteCeros { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string AosCuidadosDe { get; set; } = string.Empty;

        [Required]
        public string FormaEnvio { get; set; } = string.Empty;

        [Required]
        [MaxLength(1000)]
        public string Observacoes { get; set; } = string.Empty;

        [Required]
        public bool AcompanhaFrascos { get; set; }
    }
}
