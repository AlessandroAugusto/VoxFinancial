using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Npgsql;
using NpgsqlTypes;
using Vox.Financial.Domain.Interfaces.Repositories;
using Vox.Financial.Domain.Responses;

namespace Vox.Financial.Infrastructure.Repositories
{
    public class ClienteContratoRepository : IClienteContratoRepository
    {
        private readonly ILogger _logger;
        public IConfiguration Configuration { get; }
        public ClienteContratoRepository(ILogger logger, IConfiguration configuration)
        {
            _logger = logger;
            Configuration = configuration;
        }

        public async Task<ClienteResumoResponse> SelecionaResumoCliente(String cpfCnpj)
        {
            var retorno = new ClienteResumoResponse();
            try
            {
                string Sql = "select nr_contratos_ativos, nr_parcelas, nr_parcela_pagas, nr_parcelas_atraso, nr_parcela_vencer, pct_parcelas_pg_emdia, sl_devedor from tb_resumo_cliente_contrato where  where nr_cpfcnpj = :cpfCnpj";

                NpgsqlConnection connection = new NpgsqlConnection(Configuration.GetSection("ConnectionString").ToString());
                _logger.LogInformation($"ConnectionString capturada com sucesso.");

                NpgsqlCommand command = new NpgsqlCommand(Sql, connection);
                _logger.LogInformation($"Comando do Postgre construido com sucesso.");

                connection.Open();
                _logger.LogInformation($"Conexão aberta com sucesso.");

                command.Parameters.AddWithValue(":cpfCnpj", NpgsqlDbType.Varchar, cpfCnpj);

                var reader = await command.ExecuteReaderAsync();
                _logger.LogInformation($"Comando executado com sucesso.");
                if (reader.HasRows)
                {
                    retorno.IsSuccess = true;
                    retorno.StatusCode = StatusCodes.Status200OK;
                    while (reader.Read())
                    {
                        retorno.QuantidadeContratosAtivos = int.Parse(reader["nr_contratos_ativos"].ToString()); ;
                        retorno.QuantidadeParcelas = int.Parse(reader["nr_parcelas"].ToString()); ;
                        retorno.QuantidadeParcelasPagas = int.Parse(reader["nr_parcela_pagas"].ToString()); ;
                        retorno.QuantidadeParcelasAtraso = int.Parse(reader["nr_parcelas_atraso"].ToString()); ;
                        retorno.QuantidadeParcelasVencer = int.Parse(reader["nr_parcela_vencer"].ToString()); ;
                        retorno.PercentualParcelaPagasEmDia = double.Parse(reader["pct_parcelas_pg_emdia"].ToString()); ;
                        retorno.SaldoDevedorConsolidado = decimal.Parse(reader["sl_devedor"].ToString());
                 }
                    retorno.Message = $"Operação realizada com sucesso.";
                    _logger.LogInformation($"Operação realizada com sucesso.");
                }
                else
                {
                    retorno.IsSuccess = true;
                    retorno.StatusCode = StatusCodes.Status404NotFound;
                    retorno.Message = $"Contratos de Financiamento não encontrado.";
                    _logger.LogInformation($"Contratos de Financiamento não encontrado.");
                }
                connection.Close();
                _logger.LogInformation($"Conexão fechado com sucesso.");
            }
            catch (Exception ex)
            {
                retorno.IsSuccess = false;
                retorno.StatusCode = StatusCodes.Status500InternalServerError;
                retorno.Message = ex.Message;
                _logger.LogError(ex, ex.Message);
                throw;
            }
            return retorno;
        }
    }
}
