namespace ConectMaster.DTOS
{
    public class DpMoveisCreateDto
    {
        public int DepartamentoId { get; set; }
        public string Aparelho { get; set; } = default!;
        public string Responsavel { get; set; } = default!;
        public string? Contato { get; set; }
        public DateTime DataDoTermo { get; set; }
        public IFormFile? TermoPdf { get; set; }
    }
}
