using GestaoAlojamentos.Data;
using GestaoAlojamentos.Entities;
using GestaoAlojamentos.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace GestaoAlojamentos.Services
{

    public class ReservasService(IDbContextFactory<ApplicationDbContext> fabrica) : IReservasService
    {
        // Regras de negócio RN-11 e RN-12.
        private const decimal TaxaIVAPadrao = 6m;

        public void CalculaValores(Reserva reserva, decimal descontoPercentagem, decimal taxaIVA)
        {
            var noites = Math.Max(1, (reserva.DataSaida - reserva.DataEntrada).Days);
            var bruto = reserva.PrecoNoite * noites * reserva.Quantidade;

            reserva.Desconto = descontoPercentagem;
            reserva.TaxaIVA = taxaIVA <= 0 ? TaxaIVAPadrao : taxaIVA;

            // RN-12: o desconto incide sobre o valor das noites, antes de IVA.
            var subtotalSemIva = Math.Round(bruto * (1 - descontoPercentagem / 100m), 2);

            reserva.Subtotal = Math.Round(subtotalSemIva / (1 + reserva.TaxaIVA / 100m), 2);
            reserva.ValorIVA = Math.Round(subtotalSemIva - reserva.Subtotal, 2);
            reserva.Total = subtotalSemIva;
        }

        public async Task<bool> CriaReservaAsync(Reserva reserva, ApplicationUser cliente)
        {
            await using var contexto = await fabrica.CreateDbContextAsync();

            var alojamento = await contexto.Alojamentos
                .FirstOrDefaultAsync(a => a.Id == reserva.AlojamentoId);

            // RN-08: não se reserva o que não está disponível nem o que não tem stock.
            if (alojamento is null || !alojamento.Ativo || !alojamento.Visivel
                || !alojamento.DisponivelParaReserva || alojamento.Stock < reserva.Quantidade)
            {
                return false;
            }

            reserva.Referencia = GeraReferencia();
            reserva.DataReserva = DateTime.Now;
            reserva.Estado = EstadoReserva.Pendente;
            reserva.PrecoNoite = alojamento.PrecoNoite;

            contexto.Reservas.Add(reserva);

            // RN-19: o stock baixa quando a reserva é criada.
            alojamento.Stock -= reserva.Quantidade;

            await contexto.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ConfirmaAsync(int reservaId)
        {
            await using var contexto = await fabrica.CreateDbContextAsync();
            var reserva = await contexto.Reservas.FirstOrDefaultAsync(r => r.Id == reservaId);

            if (reserva is null || reserva.Estado != EstadoReserva.Pendente)
            {
                return false;
            }

            reserva.Estado = EstadoReserva.Confirmada;
            await contexto.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RejeitaAsync(int reservaId, string? motivo)
        {
            await using var contexto = await fabrica.CreateDbContextAsync();

            var reserva = await contexto.Reservas
                .Include(r => r.Alojamento)
                .FirstOrDefaultAsync(r => r.Id == reservaId);

            // RN-16: só uma reserva por confirmar pode ser rejeitada.
            if (reserva is null || reserva.Estado != EstadoReserva.Pendente)
            {
                return false;
            }

            reserva.Estado = EstadoReserva.Rejeitada;
            reserva.Observacoes = motivo;

            // RN-19 (inverso): rejeitar devolve o stock.
            if (reserva.Alojamento is not null)
            {
                reserva.Alojamento.Stock += reserva.Quantidade;
            }

            await contexto.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CancelaAsync(int reservaId)
        {
            await using var contexto = await fabrica.CreateDbContextAsync();

            var reserva = await contexto.Reservas
                .Include(r => r.Alojamento)
                .FirstOrDefaultAsync(r => r.Id == reservaId);

            // RN-17: uma reserva já paga não é cancelada por esta via.
            if (reserva is null || reserva.Estado == EstadoReserva.Cancelada
                || reserva.Estado == EstadoReserva.Paga || reserva.Estado == EstadoReserva.Concluida)
            {
                return false;
            }

            reserva.Estado = EstadoReserva.Cancelada;

            if (reserva.Alojamento is not null)
            {
                reserva.Alojamento.Stock += reserva.Quantidade;
            }

            await contexto.SaveChangesAsync();
            return true;
        }

        public async Task<Recibo?> PagaAsync(int reservaId, MetodoPagamento metodo, string referencia)
        {
            await using var contexto = await fabrica.CreateDbContextAsync();

            var reserva = await contexto.Reservas
                .Include(r => r.Alojamento)
                .Include(r => r.Cliente)
                .Include(r => r.Recibo)
                .FirstOrDefaultAsync(r => r.Id == reservaId);

            // RN-15: só se paga uma reserva confirmada, e só uma vez.
            if (reserva is null || reserva.Estado != EstadoReserva.Confirmada || reserva.Recibo is not null)
            {
                return null;
            }

            reserva.Estado = EstadoReserva.Paga;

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
                MetodoPagamento = metodo,
                ReferenciaPagamento = referencia,
                Pago = true,
                Expedido = false
            };

            contexto.Recibos.Add(recibo);
            await contexto.SaveChangesAsync();

            return recibo;
        }

        public async Task<bool> ExpedirDocumentoAsync(int reciboId)
        {
            await using var contexto = await fabrica.CreateDbContextAsync();
            var recibo = await contexto.Recibos.FirstOrDefaultAsync(r => r.Id == reciboId);

            if (recibo is null)
            {
                return false;
            }

            recibo.Expedido = true;
            await contexto.SaveChangesAsync();
            return true;
        }

        // AAAA + contador sequencial, para a referência e o número do recibo
        // serem legíveis e únicos (o índice UNIQUE na BD é a garantia final).
        public string GeraReferencia() => $"MH-{DateTime.Now:yyyy}-{DateTime.Now.Ticks % 1000000:D6}";
        public string GeraNumeroRecibo() => $"REC-{DateTime.Now:yyyy}-{DateTime.Now.Ticks % 1000000:D6}";
    }
}
