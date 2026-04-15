namespace WebApplication2.src.Controllers
{
    public class LicitacaoRequest
    {
        public string DataHoraAberturaProcesso { get; set; } = string.Empty;
        public int CodigoComprador { get; set; }
        public string DataHoraInicioPropostas { get; set; } = string.Empty;
        public string DataHoraFimPropostas { get; set; } = string.Empty;
        public string? Observacoes { get; set; }
        public string? Resumo { get; set; }
        public string NumeroProcesso { get; set; } = string.Empty;
    }
}
