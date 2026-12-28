namespace RESTfulAPI.Services
{
    /// <summary>
    /// Cria o token JWT devolvido no login. O Identity valida a password;
    /// este serviço assina o token que o cliente passa a enviar em cada pedido.
    /// </summary>
    public interface ITokenService
    {
        Task<(string Token, DateTime Expira)> CriarAsync(
            string utilizadorId, string email, string nomeCompleto, IList<string> roles);
    }
}
