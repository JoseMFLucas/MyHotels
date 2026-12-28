using RESTfulAPI.DTOs;
using RESTfulAPI.Entities;

namespace RESTfulAPI.Mappers
{
    public static class ReservaMapper
    {
        public static ReservaDTO ParaDTO(Reserva r) => new()
        {
            Id = r.Id,
            Referencia = r.Referencia,
            ClienteId = r.ClienteId,
            Cliente = r.Cliente?.NomeCompleto ?? string.Empty,
            Hotel = r.Itens.FirstOrDefault()?.Alojamento?.Hotel ?? string.Empty,
            Itens = r.Itens.Select(ItemParaDTO).ToList(),
            DataEntrada = r.DataEntrada,
            DataSaida = r.DataSaida,
            Noites = r.Noites,
            NumeroHospedes = r.NumeroHospedes,
            Subtotal = r.Subtotal,
            TaxaIVA = r.TaxaIVA,
            ValorIVA = r.ValorIVA,
            Total = r.Total,
            Estado = r.Estado,
            EstadoTexto = r.Estado.ToString(),
            DataReserva = r.DataReserva,
            Recibo = r.Recibo is null ? null : ReciboMapper.ParaDTO(r.Recibo)
        };

        private static ItemReservaDTO ItemParaDTO(ItemReserva i) => new()
        {
            AlojamentoId = i.AlojamentoId,
            Alojamento = i.Alojamento?.Nome ?? string.Empty,
            Quantidade = i.Quantidade,
            PrecoNoite = i.PrecoNoite,
            Desconto = i.Desconto,
            Total = i.Total
        };
    }

    public static class ReciboMapper
    {
        public static ReciboDTO ParaDTO(Recibo r) => new()
        {
            Id = r.Id,
            NumeroRecibo = r.NumeroRecibo,
            ReservaId = r.ReservaId,
            ReferenciaReserva = r.Reserva?.Referencia ?? string.Empty,
            DataEmissao = r.DataEmissao,
            DataPagamento = r.DataPagamento,
            NomeCliente = r.NomeCliente,
            NIF = r.NIF,
            MoradaFaturacao = r.MoradaFaturacao,
            Subtotal = r.Subtotal,
            TaxaIVA = r.TaxaIVA,
            ValorIVA = r.ValorIVA,
            Total = r.Total,
            MetodoPagamento = r.MetodoPagamento,
            MetodoPagamentoTexto = r.MetodoPagamento.ToString(),
            Pago = r.Pago,
            Expedido = r.Expedido
        };
    }
}
