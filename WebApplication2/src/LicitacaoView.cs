namespace WebApplication2.src
{
    public class LicitacaoView
    {
        public int Id { get; set; }

        public DateTime DataHoraCadastro { get; set; }

        public DateTime DataHoraAberturaProcesso { get; set; }

        public int CodigoComprador { get; set; }

        public DateTime DataHoraInicioPropostas { get; set; }

        public DateTime DataHoraFimPropostas { get; set; }

        public string? Observacoes { get; set; }

        public string? Resumo {  get; set; }

        public string NumeroProcesso { get; set; }
    }
}
