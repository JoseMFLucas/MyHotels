using System.ComponentModel.DataAnnotations;

namespace RESTfulAPI.DTOs
{
    /// <summary>
    /// Dados pedidos a um Cliente no registo (ponto 8 do enunciado: "os dados
    /// solicitados para o registo de um Cliente devem ser específicos deste tipo
    /// de cliente"). São mais do que os de um utilizador comum: nome completo,
    /// NIF, telemóvel, nacionalidade, data de nascimento e morada de faturação.
    /// </summary>
    public class ClienteRegistoDTO
    {
        [Required(ErrorMessage = "O nome completo é obrigatório.")]
        [StringLength(120, MinimumLength = 5)]
        public string NomeCompleto { get; set; } = string.Empty;

        [Required(ErrorMessage = "O email é obrigatório.")]
        [EmailAddress(ErrorMessage = "O email não tem um formato válido.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "A password é obrigatória.")]
        [StringLength(100, MinimumLength = 6,
            ErrorMessage = "A password tem de ter pelo menos 6 caracteres.")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "A confirmação da password é obrigatória.")]
        [Compare(nameof(Password), ErrorMessage = "As passwords não coincidem.")]
        public string ConfirmacaoPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "O NIF é obrigatório.")]
        [StringLength(9, MinimumLength = 9, ErrorMessage = "O NIF tem de ter 9 dígitos.")]
        [RegularExpression("^[0-9]{9}$", ErrorMessage = "O NIF só pode ter dígitos.")]
        public string NIF { get; set; } = string.Empty;

        [Required(ErrorMessage = "O telemóvel é obrigatório.")]
        [StringLength(20)]
        public string Telemovel { get; set; } = string.Empty;

        [StringLength(2)]
        public string? Nacionalidade { get; set; }

        [Required(ErrorMessage = "A data de nascimento é obrigatória.")]
        public DateTime DataNascimento { get; set; }

        // ----- Morada de faturação (criada na tabela Moradas) -----

        [Required(ErrorMessage = "A rua é obrigatória.")]
        [StringLength(150)]
        public string Rua { get; set; } = string.Empty;

        [Required(ErrorMessage = "O número é obrigatório.")]
        [StringLength(20)]
        public string Numero { get; set; } = string.Empty;

        [StringLength(20)]
        public string? Andar { get; set; }

        [Required(ErrorMessage = "O código postal é obrigatório.")]
        [StringLength(8, MinimumLength = 4)]
        public string CodigoPostal { get; set; } = string.Empty;

        [Required(ErrorMessage = "A localidade é obrigatória.")]
        [StringLength(60)]
        public string Localidade { get; set; } = string.Empty;

        [StringLength(60)]
        public string Pais { get; set; } = "Portugal";
    }

    /// <summary>Dados que a API devolve sobre um cliente (nunca a password).</summary>
    public class ClienteDTO
    {
        public string Id { get; set; } = string.Empty;
        public string NomeCompleto { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? NIF { get; set; }
        public string? Telemovel { get; set; }
        public string? Nacionalidade { get; set; }
        public DateTime? DataNascimento { get; set; }
        public bool EstadoCliente { get; set; }
        public string EstadoClienteTexto { get; set; } = string.Empty;
        public DateTime DataRegisto { get; set; }
        public string? MoradaFaturacao { get; set; }
    }

    /// <summary>Resposta do login: o token JWT e os dados do utilizador.</summary>
    public class LoginRespostaDTO
    {
        public string Token { get; set; } = string.Empty;
        public DateTime Expira { get; set; }
        public string UtilizadorId { get; set; } = string.Empty;
        public string NomeCompleto { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public IList<string> Roles { get; set; } = new List<string>();
    }

    public class LoginDTO
    {
        [Required(ErrorMessage = "O email é obrigatório.")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "A password é obrigatória.")]
        public string Password { get; set; } = string.Empty;
    }
}
