namespace RCLAPI.DTOs;

// O que chega do POST /api/Auth/login.
//   Token:  o JWT, que vai no header "Authorization: Bearer ..." dos pedidos seguintes.
//   Expira: quando deixa de valer (hora UTC). Depois disso é preciso entrar outra vez.
// O token é um segredo: nunca vai para o localStorage nem para o ecrã.
public record SessaoDto(string Token, DateTime Expira, string UtilizadorId, string NomeCompleto,
    string Email, List<string> Roles);
