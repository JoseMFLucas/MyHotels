using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace RESTfulAPI.Services
{
    public class TokenService(IConfiguration configuracao) : ITokenService
    {
        public Task<(string Token, DateTime Expira)> CriarAsync(
            string utilizadorId, string email, string nomeCompleto, IList<string> roles)
        {
            var chave = configuracao["Jwt:Chave"]
                ?? throw new InvalidOperationException("Falta a chave Jwt:Chave.");

            var horas = int.TryParse(configuracao["Jwt:DuracaoHoras"], out var h) ? h : 8;
            var expira = DateTime.UtcNow.AddHours(horas);

            // Cada role vai como claim "role": é isso que faz o
            // [Authorize(Roles = "...")] funcionar nos controllers.
            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, utilizadorId),
                new(ClaimTypes.NameIdentifier, utilizadorId),
                new(ClaimTypes.Email, email),
                new(ClaimTypes.Name, nomeCompleto),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

            var credenciais = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(chave)),
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: configuracao["Jwt:Emissor"],
                audience: configuracao["Jwt:Publico"],
                claims: claims,
                expires: expira,
                signingCredentials: credenciais);

            return Task.FromResult((new JwtSecurityTokenHandler().WriteToken(token), expira));
        }
    }
}
