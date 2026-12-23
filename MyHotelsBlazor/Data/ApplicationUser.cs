using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Identity;
using MyHotelsBlazor.Entities;

namespace MyHotelsBlazor.Data
{
    // O Utilizador do modelo ER. Herda de IdentityUser, que já traz
    // Id, Email, PasswordHash e PhoneNumber (o Telemóvel do modelo ER).
    // Os roles (Administrador, Funcionario, Cliente) são as tabelas AspNetRoles e
    // AspNetUserRoles do Identity: é a relação "tem" entre Utilizador e Role.
    public class ApplicationUser : IdentityUser
    {
        [StringLength(150)]
        public string? Nome { get; set; }

        [StringLength(9)]
        public string? NIF { get; set; }

        public DateOnly? DataNascimento { get; set; }

        // Número de pessoas do agregado familiar.
        public int? AgregadoFamiliar { get; set; }

        // "Pendente" (acabou de se registar), "Ativo" ou "Inativo".
        [StringLength(20)]
        public string Estado { get; set; } = "Pendente";

        public DateTime DataRegisto { get; set; } = DateTime.Now;

        [JsonIgnore]
        public ICollection<UtilizadorMorada>? moradas { get; set; }

        [JsonIgnore]
        public ICollection<Favorito>? favoritos { get; set; }

        [JsonIgnore]
        public ICollection<Reserva>? reservas { get; set; }

        [JsonIgnore]
        public ICollection<Imagem>? imagens { get; set; }
    }
}
