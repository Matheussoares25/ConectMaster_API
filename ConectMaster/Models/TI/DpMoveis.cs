using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ConectMaster.Models.Financeiro;

namespace ConectMaster.Models.TI
{
    public class DpMoveis
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Departamento { get; set; } = string.Empty;

        public int? DepartamentoId { get; set; }

        [ForeignKey(nameof(DepartamentoId))]
        public Departamento? DepartamentoCadastro { get; set; }

        [Required]
        [MaxLength(150)]
        public string Aparelho { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Responsavel { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? Contato { get; set; }

        [DataType(DataType.Date)]
        public DateTime DataDoTermo { get; set; }

        [MaxLength(255)]
        public string? NomeArquivoTermo { get; set; }

        public byte[]? ConteudoTermoPdf { get; set; }
    }
}
