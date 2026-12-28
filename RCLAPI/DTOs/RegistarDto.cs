using System.ComponentModel.DataAnnotations;

namespace RCLAPI.DTOs;

// O que vai no POST /api/Clientes/registar, e o modelo do formulário Registar.
// O estado "Pendente" não vai aqui: é a API que o põe
// (se fosse o cliente a mandá-lo, podia mandar "aprovado").
// As validações são as mesmas da API: aqui avisam mais cedo, lá é que protegem.
public class RegistarDto : IValidatableObject
{
    [Required(ErrorMessage = "Escreve o nome completo.")]
    [StringLength(120, MinimumLength = 5, ErrorMessage = "O nome tem entre 5 e 120 carateres.")]
    public string NomeCompleto { get; set; } = "";

    [Required(ErrorMessage = "Escreve o email.")]
    [EmailAddress(ErrorMessage = "O email não é válido.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Escreve a palavra-passe.")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*\d).{6,100}$",
        ErrorMessage = "Pelo menos 6 carateres, com uma letra minúscula e um algarismo.")]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "Repete a palavra-passe.")]
    [Compare(nameof(Password), ErrorMessage = "As duas palavras-passe não são iguais.")]
    public string ConfirmacaoPassword { get; set; } = "";

    [Required(ErrorMessage = "Escreve o NIF.")]
    [RegularExpression(@"^\d{9}$", ErrorMessage = "O NIF tem 9 algarismos.")]
    public string NIF { get; set; } = "";

    [Required(ErrorMessage = "Escreve o telemóvel.")]
    [RegularExpression(@"^9\d{8}$", ErrorMessage = "O telemóvel tem 9 algarismos e começa por 9.")]
    public string Telemovel { get; set; } = "";

    [Required(ErrorMessage = "Escolhe a data de nascimento.")]
    public DateTime? DataNascimento { get; set; }

    [RegularExpression("^[A-Z]{2}$", ErrorMessage = "Duas letras maiúsculas, como PT.")]
    public string Nacionalidade { get; set; } = "PT";

    // A morada de faturação, que aparece no recibo.
    [Required(ErrorMessage = "Escreve a rua.")]
    [StringLength(150, ErrorMessage = "A rua tem no máximo 150 carateres.")]
    public string Rua { get; set; } = "";

    [Required(ErrorMessage = "Escreve o número.")]
    [StringLength(20, ErrorMessage = "No máximo 20 carateres.")]
    public string Numero { get; set; } = "";

    [StringLength(20, ErrorMessage = "No máximo 20 carateres.")]
    public string? Andar { get; set; }

    [Required(ErrorMessage = "Escreve o código postal.")]
    [RegularExpression(@"^\d{4}-\d{3}$", ErrorMessage = "O código postal é assim: 3000-123.")]
    public string CodigoPostal { get; set; } = "";

    [Required(ErrorMessage = "Escreve a localidade.")]
    [StringLength(60, ErrorMessage = "A localidade tem no máximo 60 carateres.")]
    public string Localidade { get; set; } = "";

    // Uma regra que não cabe num atributo: só maiores de 18 anos.
    public IEnumerable<ValidationResult> Validate(ValidationContext contexto)
    {
        if (DataNascimento > DateTime.Today.AddYears(-18))
            yield return new ValidationResult("Tens de ter pelo menos 18 anos.", [nameof(DataNascimento)]);
    }
}
