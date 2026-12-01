namespace ConectMaster.Models.Comercial
{
    public class FormularioRepresentantes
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
        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
        public DateTime? AtualizadoEm { get; set; }
        public int? CriadoPorId { get; set; }

        public Usuarios? CriadoPor { get; set; }
        public ICollection<Valvula> Valvulas { get; set; } = new List<Valvula>();
        public ICollection<Frasco> Frascos { get; set; } = new List<Frasco>();
    }
}
