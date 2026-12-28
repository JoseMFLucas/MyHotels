namespace RCLAPI.Servicos;

// A sessão do cliente, vista pelo resto da app.
// Uma interface, duas implementações, uma em cada app:
//   SessaoWeb  (MyHotelsWeb):  o token fica na memória do SERVIDOR do frontend;
//                              o browser só tem um cookie HttpOnly com o número da sessão.
//   SessaoMaui (MyHotelsMaui): o token fica no SecureStorage do telemóvel/PC.
// A ApiClienteBase e os componentes só conhecem esta interface:
// não precisam de saber onde cada plataforma guarda o token.
public interface ISessaoUtilizador
{
    // O token JWT desta sessão, ou null se ninguém tiver entrado.
    Task<string?> ObterTokenAsync();

    // A API recusou o token (401: expirou). Esquece-o: o cliente tem de entrar outra vez.
    Task TerminarAsync();

    // O cliente carregou em Sair.
    Task SairAsync();
}
