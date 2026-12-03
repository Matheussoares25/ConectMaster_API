namespace ConectMaster.Models.Comercial
{
    public class Valvula
    {
        public int Id { get; set; }
        public int? FormularioRepresentantesId { get; set; }
        public string Registro { get; set; } = string.Empty;
        public string Produto { get; set; } = string.Empty;
        public int Quantidade { get; set; }

        public FormularioRepresentantes? FormularioRepresentantes { get; set; }
    }
}
