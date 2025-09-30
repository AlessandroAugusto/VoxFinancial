using System.ComponentModel;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Npgsql;
using NpgsqlTypes;
using Vox.Financial.Domain.Enums;
using Vox.Financial.Domain.Interfaces.Repositories;
using Vox.Financial.Domain.Requests;
using Vox.Financial.Domain.Responses;
using static Vox.Financial.Domain.Responses.ContratoFinanciamentoResponse;
using static Vox.Financial.Domain.Responses.PagamentoContratoFinanciamentoResponse;

namespace Vox.Financial.Infrastructure.Repositories
{
    public class ContratoFinanciamentoRepository : IContratoFinanciamentoRepository
    {
        private readonly ILogger _logger;
        public IConfiguration Configuration { get; }
        public ContratoFinanciamentoRepository(ILogger logger, IConfiguration configuration)
        {
            _logger = logger;
            Configuration = configuration;
        }

        public async Task<PadraoResponse> InsertContratoFinanciamentoAsync(ContratoFinanciamentoRequest request)
        {
            var operation = new PadraoResponse();

            try
            {
                string Sql = "insert into tb_contrato_financiamento(id, nr_cpfcnpj, vl_total, vl_txmensal, nr_prazo_meses, dt_venc_prim_parc, id_tipo_veiculo, id_condicao_veiculo) values (:id, :cpfCnpj, :valorTotal, :taxaMensal, :prazoMeses, :dtVencimentoPrimParc, :tipoVeiculo, :condicaoVeiculo)";

                NpgsqlConnection connection = new NpgsqlConnection(Configuration.GetSection("ConnectionString").ToString());
                _logger.LogInformation($"ConnectionString capturada com sucesso.");

                NpgsqlCommand command = new NpgsqlCommand(Sql, connection);
                _logger.LogInformation($"Comando do Postgre construido com sucesso.");

                connection.Open();
                _logger.LogInformation($"Conexão aberta com sucesso.");

                command.Parameters.AddWithValue(":id", NpgsqlDbType.Uuid, request.ContratoId.GetHashCode());
                command.Parameters.AddWithValue(":cpfCnpj", NpgsqlDbType.Varchar, request.ClienteCpfCnpj);
                command.Parameters.AddWithValue(":valorTotal", NpgsqlDbType.Bigint, request.ValorTotal);
                command.Parameters.AddWithValue(":taxaMensal", NpgsqlDbType.Bigint, request.TaxaMensal);
                command.Parameters.AddWithValue(":prazoMeses", NpgsqlDbType.Integer, request.PrazoMeses);
                command.Parameters.AddWithValue(":dtVencimentoPrimParc", NpgsqlDbType.Date, request.DataVencimentoPrimeiraParcela);
                command.Parameters.AddWithValue(":tipoVeiculo", NpgsqlDbType.Integer, request.TipoVeiculo);
                command.Parameters.AddWithValue(":condicaoVeiculo", NpgsqlDbType.Integer, request.CondicaoVeiculo);

                var commandQuery = await command.ExecuteNonQueryAsync();
                _logger.LogInformation($"Comando executado com sucesso.");

                if (commandQuery > 0)
                {
                    operation.IsSuccess = true;
                    operation.StatusCode = StatusCodes.Status200OK;
                    operation.Message = "Inclusão realizada com sucesso.";
                    _logger.LogInformation($"Inclusão realizada com sucesso.");
                }
                else
                {
                    operation.IsSuccess = false;
                    operation.StatusCode = StatusCodes.Status417ExpectationFailed;
                    operation.Message = "A inserção do contrato de financiamento não foi realizado.";
                    _logger.LogInformation("A inserção do contrato de financiamento não foi realizado.");
                }
            }
            catch (Exception ex)
            {
                operation.IsSuccess = false;
                operation.StatusCode = StatusCodes.Status500InternalServerError;
                operation.Message = ex.Message;
                _logger.LogError(ex, ex.Message);
                throw;
            }
            return operation;
        }

        public async Task<ContratoFinanciamentoResponse> SelectContratoFinanciamentoAsync(ContratoFinanciamentoRequest request)
        {
            var operation = new ContratoFinanciamentoResponse();

            try
            {
                string Sql = "select id, nr_cpfcnpj, vl_total, vl_txmensal, nr_prazo_meses, dt_venc_prim_parc, id_tipo_veiculo, id_condicao_veiculo from tb_contrato_financiamento where nr_cpfcnpj = :cpfCnpj";

                NpgsqlConnection connection = new NpgsqlConnection(Configuration.GetSection("ConnectionString").ToString());
                _logger.LogInformation($"ConnectionString capturada com sucesso.");

                NpgsqlCommand command = new NpgsqlCommand(Sql, connection);
                _logger.LogInformation($"Comando do Postgre construido com sucesso.");

                connection.Open();
                _logger.LogInformation($"Conexão aberta com sucesso.");

                command.Parameters.AddWithValue(":cpfCnpj", NpgsqlDbType.Varchar, request.ClienteCpfCnpj);

                var reader = await command.ExecuteReaderAsync();
                _logger.LogInformation($"Comando executado com sucesso.");

                if (reader.HasRows)
                {
                    operation.IsSuccess = true;
                    operation.StatusCode = StatusCodes.Status200OK;
                    operation.listaContratos = new List<ContratoFinanciamento>();
                    while (reader.Read())
                    {
                        ContratoFinanciamento contratoFinanciamento = new ContratoFinanciamento();
                        contratoFinanciamento.ContratoId = (Guid)reader["id"];
                        contratoFinanciamento.ClienteCpfCnpj = reader["nr_cpfcnpj"].ToString();
                        contratoFinanciamento.ValorTotal = decimal.Parse(reader["vl_total"].ToString());
                        contratoFinanciamento.TaxaMensal = double.Parse(reader["vl_txmensal"].ToString());
                        contratoFinanciamento.PrazoMeses = int.Parse(reader["nr_prazo_meses"].ToString());
                        contratoFinanciamento.DataVencimentoPrimeiraParcela = DateTime.Parse(reader["dt_venc_prim_parc"].ToString()).ToUniversalTime();
                        contratoFinanciamento.TipoVeiculo = (TipoVeiculo)Enum.Parse(typeof(TipoVeiculo), reader["id_tipo_veiculo"].ToString());
                        contratoFinanciamento.CondicaoVeiculo = (CondicaoVeiculo)Enum.Parse(typeof(CondicaoVeiculo), reader["id_condicao_veiculo"].ToString());
                        operation.listaContratos.Add(contratoFinanciamento);
                    }
                    operation.Message = $"Operação realizada com sucesso.";
                    _logger.LogInformation($"Operação realizada com sucesso.");
                }
                else
                {
                    operation.IsSuccess = true;
                    operation.StatusCode = StatusCodes.Status404NotFound;
                    operation.Message = $"Contratos de Financiamento não encontrado.";
                    _logger.LogInformation($"Contratos de Financiamento não encontrado.");
                }
                connection.Close();
                _logger.LogInformation($"Conexão fechado com sucesso.");
            }
            catch (Exception ex)
            {
                operation.IsSuccess = false;
                operation.StatusCode = StatusCodes.Status500InternalServerError;
                operation.Message = ex.Message;
                _logger.LogError(ex, ex.Message);
                throw;
            }
            return operation;
        }

        public async Task<ContratoFinanciamentoResponse> SelectContratoByIdFinanciamentoAsync(Guid id)
        {
            var operation = new ContratoFinanciamentoResponse();

            try
            {
                string Sql = "select id, nr_cpfcnpj, vl_total, vl_txmensal, nr_prazo_meses, dt_venc_prim_parc, id_tipo_veiculo, id_condicao_veiculo from tb_contrato_financiamento where id_contrato = :id";

                NpgsqlConnection connection = new NpgsqlConnection(Configuration.GetSection("ConnectionString").ToString());
                _logger.LogInformation($"ConnectionString capturada com sucesso.");

                NpgsqlCommand command = new NpgsqlCommand(Sql, connection);
                _logger.LogInformation($"Comando do Postgre construido com sucesso.");

                connection.Open();
                _logger.LogInformation($"Conexão aberta com sucesso.");

                command.Parameters.AddWithValue(":id", NpgsqlDbType.Uuid, id);

                var reader = await command.ExecuteReaderAsync();
                _logger.LogInformation($"Comando executado com sucesso.");

                if (reader.HasRows)
                {
                    operation.IsSuccess = true;
                    operation.StatusCode = StatusCodes.Status200OK;
                    operation.listaContratos = new List<ContratoFinanciamento>();
                    while (reader.Read())
                    {
                        ContratoFinanciamento contratoFinanciamento = new ContratoFinanciamento();
                        contratoFinanciamento.ContratoId = (Guid)reader["id"];
                        contratoFinanciamento.ClienteCpfCnpj = reader["nr_cpfcnpj"].ToString();
                        contratoFinanciamento.ValorTotal = decimal.Parse(reader["vl_total"].ToString());
                        contratoFinanciamento.TaxaMensal = double.Parse(reader["vl_txmensal"].ToString());
                        contratoFinanciamento.PrazoMeses = int.Parse(reader["nr_prazo_meses"].ToString());
                        contratoFinanciamento.DataVencimentoPrimeiraParcela = DateTime.Parse(reader["dt_venc_prim_parc"].ToString()).ToUniversalTime();
                        contratoFinanciamento.TipoVeiculo = (TipoVeiculo)Enum.Parse(typeof(TipoVeiculo), reader["id_tipo_veiculo"].ToString());
                        contratoFinanciamento.CondicaoVeiculo = (CondicaoVeiculo)Enum.Parse(typeof(CondicaoVeiculo), reader["id_condicao_veiculo"].ToString());
                        operation.listaContratos.Add(contratoFinanciamento);
                    }
                    operation.Message = $"Operação realizada com sucesso.";
                    _logger.LogInformation($"Operação realizada com sucesso.");
                }
                else
                {
                    operation.IsSuccess = true;
                    operation.StatusCode = StatusCodes.Status404NotFound;
                    operation.Message = $"Contratos de Financiamento não encontrado.";
                    _logger.LogInformation($"Contratos de Financiamento não encontrado.");
                }
                connection.Close();
                _logger.LogInformation($"Conexão fechado com sucesso.");
            }
            catch (Exception ex)
            {
                operation.IsSuccess = false;
                operation.StatusCode = StatusCodes.Status500InternalServerError;
                operation.Message = ex.Message;
                _logger.LogError(ex, ex.Message);
                throw;
            }
            return operation;
        }

        public async Task<PadraoResponse> DeleteContratoFinanciamentoAsync(ContratoFinanciamentoRequest request)
        {
            var operation = new PadraoResponse();

            try
            {
                string Sql = "delete from tb_contrato_financiamento where id = :id";

                NpgsqlConnection connection = new NpgsqlConnection(Configuration.GetSection("ConnectionString").ToString());
                _logger.LogInformation($"ConnectionString capturada com sucesso.");

                NpgsqlCommand command = new NpgsqlCommand(Sql, connection);
                _logger.LogInformation($"Comando do Postgre construido com sucesso.");

                connection.Open();
                _logger.LogInformation($"Conexão aberta com sucesso.");

                command.Parameters.AddWithValue(":id", NpgsqlDbType.Uuid, request.ContratoId.GetHashCode());

                var commandQuery = await command.ExecuteNonQueryAsync();
                _logger.LogInformation($"Comando executado com sucesso.");

                if (commandQuery > 0)
                {
                    operation.IsSuccess = true;
                    operation.StatusCode = StatusCodes.Status200OK;
                    operation.Message = "Exclusão realizada com sucesso.";
                    _logger.LogInformation($"Exclusão realizada com sucesso.");
                }
                else
                {
                    operation.IsSuccess = false;
                    operation.StatusCode = StatusCodes.Status417ExpectationFailed;
                    operation.Message = "A exclusão do contrato de financiamento não foi realizado.";
                    _logger.LogInformation("A exclusão do contrato de financiamento não foi realizado.");
                }
            }
            catch (Exception ex)
            {
                operation.IsSuccess = false;
                operation.StatusCode = StatusCodes.Status500InternalServerError;
                operation.Message = ex.Message;
                _logger.LogError(ex, ex.Message);
                throw;
            }
            return operation;
        }

        public async Task<PagamentoContratoFinanciamentoResponse> SelectPagamentoByIdFinanciamentoAsync(Guid id)
        {
            var operation = new PagamentoContratoFinanciamentoResponse();

            try
            {
                string Sql = "select id, id_contrato, vl_parcela, dt_vencto, sl_devedor, id_pagamento from tb_pagto_contrato where id = :id";

                NpgsqlConnection connection = new NpgsqlConnection(Configuration.GetSection("ConnectionString").ToString());
                _logger.LogInformation($"ConnectionString capturada com sucesso.");

                NpgsqlCommand command = new NpgsqlCommand(Sql, connection);
                _logger.LogInformation($"Comando do Postgre construido com sucesso.");

                connection.Open();
                _logger.LogInformation($"Conexão aberta com sucesso.");

                command.Parameters.AddWithValue(":id", NpgsqlDbType.Uuid, id);

                var reader = await command.ExecuteReaderAsync();
                _logger.LogInformation($"Comando executado com sucesso.");

                if (reader.HasRows)
                {
                    operation.IsSuccess = true;
                    operation.StatusCode = StatusCodes.Status200OK;
                    operation.listaPagamentoContrato = new List<PagamentoContratoFinanciamento>();
                    while (reader.Read())
                    {
                        PagamentoContratoFinanciamento pagamentoContrato = new PagamentoContratoFinanciamento();
                        pagamentoContrato.id = (Guid)reader["id"];
                        pagamentoContrato.idContrato = (Guid)reader["id_contrato"];
                        pagamentoContrato.ValorParcela = decimal.Parse(reader["vl_parcela"].ToString());
                        pagamentoContrato.DataVencimento = DateTime.Parse(reader["dt_vencto"].ToString()).ToUniversalTime();
                        pagamentoContrato.SaldoDevedor = decimal.Parse(reader["sl_devedor"].ToString());
                        pagamentoContrato.IdentificadorPagamento = (IdentificadorPagamento)Enum.Parse(typeof(IdentificadorPagamento), reader["id_pagamento"].ToString());
                        operation.listaPagamentoContrato.Add(pagamentoContrato);
                    }
                    operation.Message = $"Operação realizada com sucesso.";
                    _logger.LogInformation($"Operação realizada com sucesso.");
                }
                else
                {
                    operation.IsSuccess = true;
                    operation.StatusCode = StatusCodes.Status404NotFound;
                    operation.Message = $"Contratos de Financiamento não encontrado.";
                    _logger.LogInformation($"Contratos de Financiamento não encontrado.");
                }
                connection.Close();
                _logger.LogInformation($"Conexão fechado com sucesso.");
            }
            catch (Exception ex)
            {
                operation.IsSuccess = false;
                operation.StatusCode = StatusCodes.Status500InternalServerError;
                operation.Message = ex.Message;
                _logger.LogError(ex, ex.Message);
                throw;
            }
            return operation;
        }

        public async Task<PagamentoContratoFinanciamentoResponse> SelectPagamentoByIdContratoPagasFinanciamentoAsync(Guid id)
        {
            var operation = new PagamentoContratoFinanciamentoResponse();

            try
            {
                string Sql = "select id, id_contrato, vl_parcela, dt_vencto, sl_devedor, id_pagamento from tb_pagto_contrato where id = :id_contrato and id_pagamento not in (1,5)";

                NpgsqlConnection connection = new NpgsqlConnection(Configuration.GetSection("ConnectionString").ToString());
                _logger.LogInformation($"ConnectionString capturada com sucesso.");

                NpgsqlCommand command = new NpgsqlCommand(Sql, connection);
                _logger.LogInformation($"Comando do Postgre construido com sucesso.");

                connection.Open();
                _logger.LogInformation($"Conexão aberta com sucesso.");

                command.Parameters.AddWithValue(":id", NpgsqlDbType.Uuid, id);

                var reader = await command.ExecuteReaderAsync();
                _logger.LogInformation($"Comando executado com sucesso.");

                if (reader.HasRows)
                {
                    operation.IsSuccess = true;
                    operation.StatusCode = StatusCodes.Status200OK;
                    operation.listaPagamentoContrato = new List<PagamentoContratoFinanciamento>();
                    while (reader.Read())
                    {
                        PagamentoContratoFinanciamento pagamentoContrato = new PagamentoContratoFinanciamento();
                        pagamentoContrato.id = (Guid)reader["id"];
                        pagamentoContrato.idContrato = (Guid)reader["id_contrato"];
                        pagamentoContrato.ValorParcela = decimal.Parse(reader["vl_parcela"].ToString());
                        pagamentoContrato.DataVencimento = DateTime.Parse(reader["dt_vencto"].ToString()).ToUniversalTime();
                        pagamentoContrato.SaldoDevedor = decimal.Parse(reader["sl_devedor"].ToString());
                        pagamentoContrato.IdentificadorPagamento = (IdentificadorPagamento)Enum.Parse(typeof(IdentificadorPagamento), reader["id_pagamento"].ToString());
                        operation.listaPagamentoContrato.Add(pagamentoContrato);
                    }
                    operation.Message = $"Operação realizada com sucesso.";
                    _logger.LogInformation($"Operação realizada com sucesso.");
                }
                else
                {
                    operation.IsSuccess = true;
                    operation.StatusCode = StatusCodes.Status404NotFound;
                    operation.Message = $"Contratos de Financiamento não encontrado.";
                    _logger.LogInformation($"Contratos de Financiamento não encontrado.");
                }
                connection.Close();
                _logger.LogInformation($"Conexão fechado com sucesso.");
            }
            catch (Exception ex)
            {
                operation.IsSuccess = false;
                operation.StatusCode = StatusCodes.Status500InternalServerError;
                operation.Message = ex.Message;
                _logger.LogError(ex, ex.Message);
                throw;
            }
            return operation;
        }

        public async Task<PadraoResponse> UpdatePagamentoContratoFinanciamentoAsync(PagamentoContratoFinanciamentoRequest request)
        {
            var operation = new PadraoResponse();

            try
            {
                string Sql = "update tb_pagto_contrato_finan set sl_devedor = : sl_devedor, id_pagamento = :id_pagamento, dt_pagamento = :dt_pagamento where id = :id";

                NpgsqlConnection connection = new NpgsqlConnection(Configuration.GetSection("ConnectionString").ToString());
                _logger.LogInformation($"ConnectionString capturada com sucesso.");

                NpgsqlCommand command = new NpgsqlCommand(Sql, connection);
                _logger.LogInformation($"Comando do Postgre construido com sucesso.");

                connection.Open();
                _logger.LogInformation($"Conexão aberta com sucesso.");

                command.Parameters.AddWithValue(":sl_devedor", NpgsqlDbType.Bigint, request.SaldoDevedor);
                command.Parameters.AddWithValue(":id_pagamento", NpgsqlDbType.Date, request.IdentificadorPagamento);
                command.Parameters.AddWithValue(":id_pagamento", NpgsqlDbType.Date, DateTime.UtcNow);
                command.Parameters.AddWithValue(":id", NpgsqlDbType.Uuid, request.id);


                var commandQuery = await command.ExecuteNonQueryAsync();
                _logger.LogInformation($"Comando executado com sucesso.");

                if (commandQuery > 0)
                {
                    operation.IsSuccess = true;
                    operation.StatusCode = StatusCodes.Status200OK;
                    operation.Message = "Inclusão realizada com sucesso.";
                    _logger.LogInformation($"Inclusão realizada com sucesso.");
                }
                else
                {
                    operation.IsSuccess = false;
                    operation.StatusCode = StatusCodes.Status417ExpectationFailed;
                    operation.Message = "A inserção do pagamento de contrato de financiamento não foi realizado.";
                    _logger.LogInformation("A inserção do pagamento de contrato de financiamento não foi realizado.");
                }
            }
            catch (Exception ex)
            {
                operation.IsSuccess = false;
                operation.StatusCode = StatusCodes.Status500InternalServerError;
                operation.Message = ex.Message;
                _logger.LogError(ex, ex.Message);
                throw;
            }
            return operation;
        }
    }
}
