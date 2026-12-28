using System.ComponentModel.DataAnnotations;
using RESTfulAPI.Entities;

namespace RESTfulAPI.DTOs
{
    public class ReservaDTO
    {
        public int Id { get; set; }
        public string Referencia { get; set; } = string.Empty;
        public string ClienteId { get; set; } = string.Empty;
        public string Cliente { get; set; } = string.Empty;
        public int AlojamentoId { get; set; }
        public string Alojamento { get; set; } = string.Empty;
        public DateTime DataEntrada { get; set; }
        public DateTime DataSaida { get; set; }
        public int Noites { get; set; }
        public int Quantidade { get; set; }
        public int NumeroHospedes { get; set; }
        public decimal PrecoNoite { get; set; }
        public decimal Desconto { get; set; }
        public decimal Subtotal { get; set; }
        public decimal TaxaIVA { get; set; }
        public decimal ValorIVA { get; set; }
        public decimal Total { get; set; }
        public EstadoReserva Estado { get; set; }
        public string EstadoTexto { get; set; } = string.Empty;
        public DateTime DataReserva { get; set; }
        public ReciboDTO? Recibo { get; set; }
    }

    /// <summary>O que o frontend envia quando o cliente reserva.</summary>
    public class ReservaCreateDTO
    {
        [Required]
        public int AlojamentoId { get; set; }

        [Required(ErrorMessage = "Escolha a data de entrada.")]
        public DateTime DataEntrada { get; set; }

        [Required(ErrorMessage = "Escolha a data de saída.")]
        public DateTime DataSaida { get; set; }

        [Range(1, 20, ErrorMessage = "O número de unidades tem de estar entre 1 e 20.")]
        public int Quantidade { get; set; } = 1;

        [Range(1, 20, ErrorMessage = "O número de hóspedes tem de estar entre 1 e 20.")]
        public int NumeroHospedes { get; set; } = 2;

        [StringLength(300)]
        public string? Observacoes { get; set; }
    }

    /// <summary>Dados do pagamento simulado (o cartão nunca é guardado).</summary>
    public class PagamentoDTO
    {
        [Required]
        public MetodoPagamento Metodo { get; set; }

        [StringLength(50)]
        public string? Referencia { get; set; }

        [StringLength(19)]
        public string? NumeroCartao { get; set; }

        [StringLength(5)]
        public string? Validade { get; set; }

        [StringLength(4)]
        public string? CVV { get; set; }
    }

    public class ReciboDTO
    {
        public int Id { get; set; }
        public string NumeroRecibo { get; set; } = string.Empty;
        public int ReservaId { get; set; }
        public string ReferenciaReserva { get; set; } = string.Empty;
        public DateTime DataEmissao { get; set; }
        public DateTime? DataPagamento { get; set; }
        public string NomeCliente { get; set; } = string.Empty;
        public string? NIF { get; set; }
        public string? MoradaFaturacao { get; set; }
        public decimal Subtotal { get; set; }
        public decimal TaxaIVA { get; set; }
        public decimal ValorIVA { get; set; }
        public decimal Total { get; set; }
        public MetodoPagamento MetodoPagamento { get; set; }
        public string MetodoPagamentoTexto { get; set; } = string.Empty;
        public bool Pago { get; set; }
        public bool Expedido { get; set; }
    }
}
