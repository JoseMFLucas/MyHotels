using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace RESTfulAPI.Entities
{
    /// <summary>
    /// Cópia da classe ApplicationUser da Gestão de Alojamentos, no namespace da API.
    /// As duas aplicações usam a MESMA tabela AspNetUsers da mesma base de dados,
    /// por isso as duas classes têm de ter exatamente as mesmas propriedades.
    /// É a API (no registo de um cliente) que preenche os campos do cliente.
    /// ATENÇÃO: esta classe não é exposta pelos DTOs — o campo PasswordHash
    /// e os restantes campos do Identity nunca saem em JSON.
    /// </summary>
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(120)]
        public string NomeCompleto { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        public DateTime? DataNascimento { get; set; }

        [StringLength(9)]
        public string? NIF { get; set; }

        [StringLength(20)]
        public string? Telemovel { get; set; }

        [StringLength(2)]
        public string? Nacionalidade { get; set; }

        /// <summary>Morada de faturação do cliente (tabela Moradas).</summary>
        public int? MoradaId { get; set; }
        public Morada? Morada { get; set; }

        /// <summary>false = Pendente, true = Ativo (aprovado por Funcionário/Admin).</summary>
        public bool EstadoCliente { get; set; } = false;

        public DateTime DataRegisto { get; set; } = DateTime.Now;

        [NotMapped]
        public string EstadoClienteTexto => EstadoCliente ? "Ativo" : "Pendente";

        public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
    }
}
