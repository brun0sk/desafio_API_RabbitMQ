namespace WebApplication2.src.Controllers
{
    public class LicitacaoUpdateRequest
    {
        public int? Id { get; set; }
        public DateTime? DataHoraAberturaProcesso { get; set; }
        public int? CodigoComprador { get; set; }
        public string? Observacoes { get; set; }
        public string? Resumo { get; set; }
        public string? NumeroProcesso { get; set; }
    }
}
