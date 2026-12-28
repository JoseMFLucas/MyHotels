using GestaoAlojamentos.Data;
using GestaoAlojamentos.Entities;

namespace GestaoAlojamentos.Interfaces
{
    /// <summary>
    /// Regras de negócio das reservas e dos recibos.
    /// Fica na Gestão de Alojamentos porque é aqui que a equipa confirma,
    /// rejeita, atualiza stock e emite o documento (ponto 8.B do enunciado).
    /// </summary>
    public interface IReservasService
    {
        /// <summary>Calcula os valores da reserva sem gravar nada.</summary>
        void CalculaValores(Reserva reserva, decimal descontoPercentagem, decimal taxaIVA);

        /// <summary>Cria a reserva e reduz o stock do alojamento.</summary>
        public Task<bool> CriaReservaAsync(Reserva reserva, ApplicationUser cliente);


        Task<bool> ConfirmaAsync(int reservaId);
        Task<bool> RejeitaAsync(int reservaId, string? motivo);
        Task<bool> CancelaAsync(int reservaId);

        /// <summary>Pagamento simulado: marca pago e emite o recibo.</summary>
        Task<Recibo?> PagaAsync(int reservaId, MetodoPagamento metodo, string referencia);

        /// <summary>Simula a expedição do documento ao cliente.</summary>
        Task<bool> ExpedirDocumentoAsync(int reciboId);

        string GeraReferencia();
        string GeraNumeroRecibo();
    }
}
