using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;
using GestaoAlojamentos.Data;
using GestaoAlojamentos.Entities;


namespace GestaoAlojamentos.Data
{
    /// <summary>
    /// Utilizador da aplicação de Gestão de Alojamentos.
    ///
    /// Roles usados (ver Inicializacao, roles "Admin" e "Funcionario"):
    ///   Admin       - administrador da cadeia de hotéis
    ///   Funcionario - funcionário da Gestão de Alojamentos
    ///
    /// NOTA IMPORTANTE sobre os clientes:
    /// os Clientes da aplicação pública MyHotels NÃO se registam aqui — registam-se
    /// através da RESTfulAPI, que grava nas mesmas tabelas AspNetUsers (a base de
    /// dados é uma só). A coluna <see cref="EstadoCliente"/> existe aqui porque a
    /// Gestão de Alojamentos precisa de os ativar/desativar (ponto 8 do enunciado).
    ///
    /// Os campos específicos do cliente (NIF, morada de faturação, etc.) só são
    /// preenchidos nos registos criados pela API; nos Admin/Funcionário ficam vazios.
    /// </summary>
    public class ApplicationUser : IdentityUser
    {
        [Required(ErrorMessage = "O nome completo é obrigatório.")]
        [StringLength(120)]
        [Display(Name = "Nome completo")]
        public string NomeCompleto { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        [Display(Name = "Data de nascimento")]
        public DateTime? DataNascimento { get; set; }

        // ----- Campos específicos do perfil Cliente (ponto 8 do enunciado) -----

        [StringLength(9)]
        [Display(Name = "NIF")]
        public string? NIF { get; set; }

        [StringLength(20)]
        [Display(Name = "Telefone")]
        public string? Telemovel { get; set; }

        [StringLength(2)]
        [Display(Name = "Nacionalidade")]
        public string? Nacionalidade { get; set; }

        /// <summary>Morada de faturação do cliente (tabela Moradas).</summary>
        [Display(Name = "Morada de faturação")]
        public int? MoradaId { get; set; }
        public Morada? Morada { get; set; }

        /// <summary>
        /// Estado do registo de cliente: um cliente que se regista na MyHotels
        /// fica "Pendente" até um Funcionário/Admin o aprovar (ponto 8.B).
        /// </summary>
        [Display(Name = "Estado do cliente")]
        public bool EstadoCliente { get; set; } = false; // false = Pendente, true = Ativo

        [Display(Name = "Data de registo")]
        public DateTime DataRegisto { get; set; } = DateTime.Now;

        [NotMapped]
        public string EstadoClienteTexto => EstadoCliente ? "Ativo" : "Pendente";

        // Reservas feitas por este cliente.
        public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
    }
}
