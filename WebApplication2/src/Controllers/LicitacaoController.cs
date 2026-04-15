using Microsoft.AspNetCore.Mvc;
using MySqlX.XDevAPI.Common;
using WebApplication2.src.Database;

namespace WebApplication2.src.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class LicitacaoController : ControllerBase
    {

        private readonly LicitacaoRepository _licitacaoRepository;

        private readonly ILogger<LicitacaoController> _logger;

        public LicitacaoController(ILogger<LicitacaoController> logger, LicitacaoRepository licitacaoRepo)
        {
            _logger = logger;
            _licitacaoRepository = licitacaoRepo;
        }

        [HttpGet(Name = "GetLicitacao")]
        public async Task<IEnumerable<LicitacaoView>> GetLicitacao(int? id_licitacao)
        {
            
            var consulta = await _licitacaoRepository.RetornaLicitacoes();

            return consulta.Select(item => new LicitacaoView
            {
                Id = item.Id,
                DataHoraCadastro = item.DataHoraCadastro,
                DataHoraAberturaProcesso = item.DataHoraAberturaProcesso,
                CodigoComprador = item.CodigoComprador,
                DataHoraInicioPropostas = item.DataHoraInicioPropostas,
                DataHoraFimPropostas = item.DataHoraFimPropostas,
                Observacoes = item.Observacoes,
                Resumo = item.Resumo,
                NumeroProcesso = item.NumeroProcesso
            });
        }

        [HttpPost(Name = "PostLicitacao")]
        public async Task<LicitacaoView?> AddLicitacao([FromBody] LicitacaoRequest request)
        {

            var consulta = await _licitacaoRepository.AdicionaLicitacao(request.DataHoraAberturaProcesso, request.CodigoComprador, request.DataHoraInicioPropostas,
                request.DataHoraFimPropostas, request.Observacoes, request.Resumo, request.NumeroProcesso);

            return consulta;
        }
        [HttpDelete(Name = "DeleteLicitacao")]
        public async Task<LicitacaoView?> DeleteLicitacao(int id_licitacao)
        {

            var consulta = await _licitacaoRepository.ApagaLicitacao(id_licitacao);

            return consulta;
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateLicitacao(int id, [FromBody] LicitacaoUpdateRequest dto)
        {
            dto.Id = id;
            var sucesso = await _licitacaoRepository.AtualizaLicitacao(dto);

            if (!sucesso) return BadRequest("Nenhum campo alterado ou registro não encontrado.");

            return NoContent();
        }
    }
}
