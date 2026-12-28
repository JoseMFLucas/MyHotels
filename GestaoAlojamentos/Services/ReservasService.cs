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

        public void CalculaValores(Reserva reserva)
        {
            // RN-12: o desconto incide sobre o valor das noites de cada alojamento.
            foreach (var item in reserva.Itens)
            {
                item.Total = Math.Round(item.PrecoNoite * reserva.Noites * item.Quantidade
                                        * (1 - item.Desconto / 100m), 2);
            }

            // Os preços já incluem IVA: aqui só se separa o imposto.
            reserva.TaxaIVA = TaxaIVAPadrao;
            reserva.Total = reserva.Itens.Sum(i => i.Total);
            reserva.Subtotal = Math.Round(reserva.Total / (1 + reserva.TaxaIVA / 100m), 2);
            reserva.ValorIVA = reserva.Total - reserva.Subtotal;
        }

        // RN-19 (inverso): rejeitar ou cancelar devolve o stock de todos os alojamentos da reserva.
        private static void DevolveStock(Reserva reserva)
        {
            foreach (var item in reserva.Itens)
            {
                if (item.Alojamento is not null)
                {
                    item.Alojamento.Stock += item.Quantidade;
                }
            }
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
                .Include(r => r.Itens).ThenInclude(i => i.Alojamento)
                .FirstOrDefaultAsync(r => r.Id == reservaId);

            // RN-16: só uma reserva por confirmar pode ser rejeitada.
            if (reserva is null || reserva.Estado != EstadoReserva.Pendente)
            {
                return false;
            }

            reserva.Estado = EstadoReserva.Rejeitada;
            reserva.Observacoes = motivo;

            DevolveStock(reserva);

            await contexto.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CancelaAsync(int reservaId)
        {
            await using var contexto = await fabrica.CreateDbContextAsync();

            var reserva = await contexto.Reservas
                .Include(r => r.Itens).ThenInclude(i => i.Alojamento)
                .FirstOrDefaultAsync(r => r.Id == reservaId);

            // RN-17: só se cancela uma reserva pendente ou confirmada. As outras ou já
            // estão pagas, ou já devolveram o stock (rejeitadas e canceladas).
            if (reserva is null || (reserva.Estado != EstadoReserva.Pendente
                && reserva.Estado != EstadoReserva.Confirmada))
            {
                return false;
            }

            reserva.Estado = EstadoReserva.Cancelada;

            DevolveStock(reserva);

            await contexto.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ConcluiAsync(int reservaId)
        {
            await using var contexto = await fabrica.CreateDbContextAsync();

            var reserva = await contexto.Reservas
                .Include(r => r.Itens).ThenInclude(i => i.Alojamento)
                .FirstOrDefaultAsync(r => r.Id == reservaId);

            // Só uma estadia paga e que já chegou ao dia de saída.
            if (reserva is null || !reserva.PodeConcluir)
            {
                return false;
            }

            reserva.Estado = EstadoReserva.Concluida;
            DevolveStock(reserva);

            await contexto.SaveChangesAsync();
            return true;
        }

        public async Task<Recibo?> PagaAsync(int reservaId, MetodoPagamento metodo, string referencia)
        {
            await using var contexto = await fabrica.CreateDbContextAsync();

            var reserva = await contexto.Reservas
                .Include(r => r.Cliente).ThenInclude(c => c!.Morada)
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
