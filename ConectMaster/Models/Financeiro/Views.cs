using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConectMaster.Models.Financeiro
{
    public class Views
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [ForeignKey("GrupoView")]
        public int? GrupoId { get; set; }
        public GrupoView? GrupoView { get; set; }
    }
}
