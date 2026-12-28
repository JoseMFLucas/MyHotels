using System.ComponentModel.DataAnnotations;

namespace RCLAPI.DTOs;

// O que vai no POST /api/Auth/login, e o modelo do formulário Entrar (Web e MAUI).
// As validações avisam o cliente logo no formulário; a API volta a verificar tudo.
public class EntrarDto
{
    [Required(ErrorMessage = "Escreve o email.")]
    [EmailAddress(ErrorMessage = "O email não é válido.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Escreve a palavra-passe.")]
    public string Password { get; set; } = "";
}
