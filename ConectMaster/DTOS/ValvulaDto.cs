using System.ComponentModel.DataAnnotations;

namespace ConectMaster.DTOS
{
    public class ValvulaDto
    {
        [Required]
        public string Registro { get; set; } = string.Empty;

        [Required]
        public string Produto { get; set; } = string.Empty;

        [Required]
        public int Quantidade { get; set; }
    }

    public class ValvulaResponseDto
    {
        public int Id { get; set; }
        public string Registro { get; set; } = string.Empty;
        public string Produto { get; set; } = string.Empty;
        public int Quantidade { get; set; }
    }
}
