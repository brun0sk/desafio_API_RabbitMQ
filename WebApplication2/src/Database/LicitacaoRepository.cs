using Dapper;
using System.Data.Common;
using WebApplication2.src;
using WebApplication2.src.Controllers;

namespace WebApplication2.src.Database
{
    public class LicitacaoRepository
    {
        private readonly DbConnection _db;
        public LicitacaoRepository(DbConnection db) {
            _db = db ?? throw new ArgumentNullException(nameof(db));
        }
        public async Task<IEnumerable<LicitacaoView>> RetornaLicitacoes()
        {
            return await _db.QueryAsync<LicitacaoView>("SELECT * FROM LICITACOES");
        }

        // Returns a Single Object (or null)
        public async Task<LicitacaoView?> RetornaLicitacao(int id)
        {
            var sql = "SELECT * FROM LICITACOES WHERE id = @id";
            return await _db.QueryFirstOrDefaultAsync<LicitacaoView>(sql, new { id });
        }
        public async Task<LicitacaoView?> AdicionaLicitacao(string dataHoraAberturaProcesso, int codigoComprador,
            string dataHoraInicioPropostas, string dataHoraFimPropostas, string? observacoes, string? resumo, string numeroProcesso)
        {

            var sql = @"
                INSERT INTO LICITACOES 
                (
                    dataHoraCadastro, 
                    dataHoraAberturaProcesso, 
                    codigoComprador, 
                    dataHoraInicioPropostas, 
                    dataHoraFimPropostas, 
                    observacoes, 
                    resumo, 
                    numeroProcesso
                )
                VALUES 
                (
                    NOW(), 
                    @dataHoraAberturaProcesso, 
                    @codigoComprador, 
                    @dataHoraInicioPropostas, 
                    @dataHoraFimPropostas, 
                    @observacoes, 
                    @resumo, 
                    @numeroProcesso
                );";
            return await _db.QueryFirstOrDefaultAsync<LicitacaoView>(sql, new { 
                dataHoraAberturaProcesso, codigoComprador, dataHoraInicioPropostas, dataHoraFimPropostas, observacoes, resumo, numeroProcesso
            });
        }
        public async Task<LicitacaoView?> ApagaLicitacao(int id)
        {
            var sql = "DELETE FROM LICITACOES WHERE id = @id";
            return await _db.QueryFirstOrDefaultAsync<LicitacaoView>(sql, new { id });
        }
        public async Task<bool> AtualizaLicitacao(LicitacaoUpdateRequest dto)
        {
            var updates = new List<string>();

            if (dto.DataHoraAberturaProcesso.HasValue)
                updates.Add("dataHoraAberturaProcesso = @DataHoraAberturaProcesso");

            if (dto.CodigoComprador.HasValue)
                updates.Add("codigoComprador = @CodigoComprador");

            if (!string.IsNullOrEmpty(dto.Observacoes))
                updates.Add("observacoes = @Observacoes");

            if (!string.IsNullOrEmpty(dto.Resumo))
                updates.Add("resumo = @Resumo");

            if (!string.IsNullOrEmpty(dto.NumeroProcesso))
                updates.Add("numeroProcesso = @NumeroProcesso");

            if (updates.Count == 0) return false;

            var sql = $@"UPDATE LICITACOES SET {string.Join(", ", updates)} WHERE id = @Id";

            var rowsAffected = await _db.ExecuteAsync(sql, dto);
            return rowsAffected > 0;
        }
    }
}
