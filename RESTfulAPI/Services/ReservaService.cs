using RESTfulAPI.DTOs;
using RESTfulAPI.Entities;
using RESTfulAPI.Erros;
using RESTfulAPI.Mappers;
using RESTfulAPI.Repositories;

namespace RESTfulAPI.Services
{
    public class ReservaService(
        IReservaRepositorio repositorio,
        IAlojamentoRepositorio alojamentos,
        IClienteRepositorio clientes) : IReservaService
    {
        // RN-11: taxa de IVA aplicada aos alojamentos (6 % em Portugal).
        private const decimal TaxaIVAPadrao = 6m;

        public async Task<Resultado<List<ReservaDTO>>> ObterDoClienteAsync(string clienteId)
        {
            var lista = await repositorio.ObterDoClienteAsync(clienteId);
            return Resultado<List<ReservaDTO>>.Ok(lista.Select(ReservaMapper.ParaDTO).ToList());
        }

        public async Task<Resultado<ReservaDTO>> ObterPorIdAsync(int id)
        {
            var reserva = await repositorio.ObterPorIdAsync(id);

            if (reserva is null)
            {
                return Resultado<ReservaDTO>.Falha(CodigosErro.NaoEncontrado,
                    $"Não existe nenhuma reserva com o id {id}.");
            }

            return Resultado<ReservaDTO>.Ok(ReservaMapper.ParaDTO(reserva));
        }

        public async Task<Resultado<ReservaDTO>> CriarAsync(string clienteId, ReservaCreateDTO dto)
        {
            var cliente = await clientes.ObterPorIdAsync(clienteId);

            if (cliente is null)
            {
                return Resultado<ReservaDTO>.Falha(CodigosErro.NaoAutorizado,
                    "A conta indicada não existe.");
            }

            // RN-06: só um cliente com o registo aprovado pode efetivar reservas.
            if (!cliente.EstadoCliente)
            {
                return Resultado<ReservaDTO>.Falha(CodigosErro.RegraNegocio,
                    "O seu registo ainda está pendente de aprovação.");
            }

            var alojamento = await alojamentos.ObterPorIdAsync(dto.AlojamentoId);

            if (alojamento is null)
            {
                return Resultado<ReservaDTO>.Falha(CodigosErro.NaoEncontrado,
                    "O alojamento indicado não existe.");
            }

            // RN-07: datas coerentes e no futuro.
            if (dto.DataSaida <= dto.DataEntrada)
            {
                return Resultado<ReservaDTO>.Falha(CodigosErro.DadosInvalidos,
                    "A data de saída tem de ser posterior à data de entrada.");
            }

            if (dto.DataEntrada < DateTime.Today)
            {
                return Resultado<ReservaDTO>.Falha(CodigosErro.DadosInvalidos,
                    "A data de entrada não pode estar no passado.");
            }

            // RN-08: não se reserva o que não está disponível nem sem stock.
            if (!alojamento.Ativo || !alojamento.DisponivelParaReserva)
            {
                return Resultado<ReservaDTO>.Falha(CodigosErro.RegraNegocio,
                    "Este alojamento não está disponível para reserva.");
            }

            if (alojamento.Stock < dto.Quantidade)
            {
                return Resultado<ReservaDTO>.Falha(CodigosErro.SemStock,
                    $"Só existem {alojamento.Stock} unidades disponíveis deste alojamento.");
            }

            // RN-09: os hóspedes têm de caber na capacidade do tipo de alojamento.
            var capacidade = (alojamento.TipoAlojamento?.Capacidade ?? 2) * dto.Quantidade;

            if (dto.NumeroHospedes > capacidade)
            {
                return Resultado<ReservaDTO>.Falha(CodigosErro.RegraNegocio,
                    $"A capacidade máxima é de {capacidade} hóspedes para esta reserva.");
            }

            var reserva = new Reserva
            {
                ClienteId = clienteId,
                AlojamentoId = alojamento.Id,
                DataEntrada = dto.DataEntrada,
                DataSaida = dto.DataSaida,
                Quantidade = dto.Quantidade,
                NumeroHospedes = dto.NumeroHospedes,
                Observacoes = dto.Observacoes,
                PrecoNoite = alojamento.PrecoNoite,
                Estado = EstadoReserva.Pendente,
                DataReserva = DateTime.Now,
                Referencia = GeraReferencia()
            };

            CalculaValores(reserva, alojamento.ModoDisponibilizacao?.Desconto ?? 0, TaxaIVAPadrao);

            await repositorio.AdicionarAsync(reserva);

            // RN-19: o stock baixa quando a reserva é criada.
            alojamento.Stock -= dto.Quantidade;
            await alojamentos.AtualizarAsync(alojamento);

            var criada = await repositorio.ObterPorIdAsync(reserva.Id);
            return Resultado<ReservaDTO>.Criado(ReservaMapper.ParaDTO(criada!));
        }

        public async Task<Resultado<ReservaDTO>> PagarAsync(int reservaId, string clienteId, PagamentoDTO dto)
        {
            var reserva = await repositorio.ObterPorIdAsync(reservaId);

            if (reserva is null)
            {
                return Resultado<ReservaDTO>.Falha(CodigosErro.NaoEncontrado,
                    $"Não existe nenhuma reserva com o id {reservaId}.");
            }

            // RN-13: cada cliente só paga as suas próprias reservas.
            if (reserva.ClienteId != clienteId)
            {
                return Resultado<ReservaDTO>.Falha(CodigosErro.NaoAutorizado,
                    "Esta reserva não lhe pertence.");
            }

            // RN-15: só se paga uma reserva confirmada, e só uma vez.
            if (reserva.Estado != EstadoReserva.Confirmada)
            {
                return Resultado<ReservaDTO>.Falha(CodigosErro.RegraNegocio,
                    "A reserva tem de estar confirmada para poder ser paga.");
            }

            if (reserva.Recibo is not null)
            {
                return Resultado<ReservaDTO>.Falha(CodigosErro.Conflito,
                    "Esta reserva já tem recibo emitido.");
            }

            // RN-20: validação mínima do meio de pagamento (pagamento simulado).
            if (dto.Metodo == MetodoPagamento.CartaoCredito
                && (string.IsNullOrWhiteSpace(dto.NumeroCartao) || dto.NumeroCartao.Length < 16))
            {
                return Resultado<ReservaDTO>.Falha(CodigosErro.DadosInvalidos,
                    "O número do cartão tem de ter pelo menos 16 dígitos (pagamento simulado).");
            }

            var recibo = new Recibo
            {
                NumeroRecibo = GeraNumeroRecibo(),
                ReservaId = reserva.Id,
                DataEmissao = DateTime.Now,
                DataPagamento = DateTime.Now,
                NomeCliente = reserva.Cliente?.NomeCompleto ?? "Cliente",
                NIF = reserva.Cliente?.NIF,
                MoradaFaturacao = reserva.Cliente?.Morada?.EnderecoCompleto,
                Subtotal = reserva.Subtotal,
                TaxaIVA = reserva.TaxaIVA,
                ValorIVA = reserva.ValorIVA,
                Total = reserva.Total,
                MetodoPagamento = dto.Metodo,
                ReferenciaPagamento = dto.Referencia,
                Pago = true,
                Expedido = false
            };

            reserva.Estado = EstadoReserva.Paga;

            await repositorio.AdicionarReciboAsync(recibo);
            await repositorio.AtualizarAsync(reserva);

            var paga = await repositorio.ObterPorIdAsync(reservaId);
            return Resultado<ReservaDTO>.Ok(ReservaMapper.ParaDTO(paga!));
        }

        public async Task<Resultado<ReciboDTO>> ObterReciboAsync(int reservaId, string clienteId)
        {
            var reserva = await repositorio.ObterPorIdAsync(reservaId);

            if (reserva is null)
            {
                return Resultado<ReciboDTO>.Falha(CodigosErro.NaoEncontrado,
                    $"Não existe nenhuma reserva com o id {reservaId}.");
            }

            if (reserva.ClienteId != clienteId)
            {
                return Resultado<ReciboDTO>.Falha(CodigosErro.NaoAutorizado,
                    "Esta reserva não lhe pertence.");
            }

            if (reserva.Recibo is null)
            {
                return Resultado<ReciboDTO>.Falha(CodigosErro.NaoEncontrado,
                    "Esta reserva ainda não tem recibo emitido.");
            }

            return Resultado<ReciboDTO>.Ok(ReciboMapper.ParaDTO(reserva.Recibo));
        }

        /// <summary>
        /// RN-12: o desconto do modo incide sobre as noites; o total mostrado é
        /// o valor a pagar e o subtotal/IVA são a decomposição fiscal.
        /// </summary>
        private static void CalculaValores(Reserva reserva, decimal descontoPercentagem, decimal taxaIVA)
        {
            var noites = Math.Max(1, (reserva.DataSaida - reserva.DataEntrada).Days);
            var bruto = reserva.PrecoNoite * noites * reserva.Quantidade;

            reserva.Desconto = descontoPercentagem;
            reserva.TaxaIVA = taxaIVA;

            var total = Math.Round(bruto * (1 - descontoPercentagem / 100m), 2);

            reserva.Total = total;
            reserva.Subtotal = Math.Round(total / (1 + taxaIVA / 100m), 2);
            reserva.ValorIVA = Math.Round(total - reserva.Subtotal, 2);
        }

        private static string GeraReferencia() =>
            $"MH-{DateTime.Now:yyyy}-{DateTime.Now.Ticks % 1000000:D6}";

        private static string GeraNumeroRecibo() =>
            $"REC-{DateTime.Now:yyyy}-{DateTime.Now.Ticks % 1000000:D6}";
    }
}
