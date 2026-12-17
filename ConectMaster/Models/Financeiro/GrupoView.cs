using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace ConectMaster.Models.Financeiro
{
    public class GrupoView
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string NomeGrupo { get; set; } = string.Empty;

        public ICollection<Views> Views { get; set; } = new List<Views>();
    }
}
