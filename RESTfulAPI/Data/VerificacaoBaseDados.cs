using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace RESTfulAPI.Data;

// Verifica a base de dados ANTES de a API começar a aceitar pedidos (como na ficha 8).
// Sem isto, uma connection string errada só se descobria com um erro pouco claro.
// Chamado no Program.cs, depois do builder.Build() e antes do app.Run().
public static class VerificacaoBaseDados
{
    // Devolve true se estiver tudo bem; false (com o erro na consola) se não.
    public static async Task<bool> ExecutarAsync(WebApplication app)
    {
        // Aqui ainda não há pedidos, por isso cria-se um "scope" à mão.
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("RESTfulAPI.BaseDados");

        var cs = new SqlConnectionStringBuilder(db.Database.GetConnectionString());
        var onde = $"servidor '{cs.DataSource}', base de dados '{cs.InitialCatalog}'";

        // 1. Consegue ligar-se? O servidor tem de responder e a base de dados tem de existir.
        try
        {
            await db.Database.OpenConnectionAsync();
            await db.Database.CloseConnectionAsync();
        }
        catch (Exception ex)
        {
            logger.LogCritical(ex,
                "A API não arrancou: não foi possível ligar à base de dados ({Onde}). " +
                "Arranque primeiro a GestaoAlojamentos, que é quem cria a base de dados.", onde);
            return false;
        }

        // 2. As tabelas e as colunas são as que as entidades esperam?
        // Cada consulta pede todas as colunas: se faltar alguma, o SQL Server recusa logo.
        try
        {
            await db.Categorias.AsNoTracking().OrderBy(c => c.Id).FirstOrDefaultAsync();
            await db.TiposAlojamento.AsNoTracking().OrderBy(t => t.Id).FirstOrDefaultAsync();
            await db.ModosDisponibilizacao.AsNoTracking().OrderBy(m => m.Id).FirstOrDefaultAsync();
            await db.Moradas.AsNoTracking().OrderBy(m => m.Id).FirstOrDefaultAsync();
            await db.Alojamentos.AsNoTracking().OrderBy(a => a.Id).FirstOrDefaultAsync();
            await db.Reservas.AsNoTracking().OrderBy(r => r.Id).FirstOrDefaultAsync();
            await db.ItensReserva.AsNoTracking().OrderBy(i => i.Id).FirstOrDefaultAsync();
            await db.Recibos.AsNoTracking().OrderBy(r => r.Id).FirstOrDefaultAsync();
        }
        catch (Exception ex)
        {
            logger.LogCritical(ex,
                "A API não arrancou: a base de dados ({Onde}) não tem as tabelas ou as colunas que as entidades esperam. " +
                "Arranque a GestaoAlojamentos (aplica as migrations) e confirme que as entidades das duas são iguais.", onde);
            return false;
        }

        logger.LogInformation("Base de dados verificada ({Onde}).", onde);
        return true;
    }
}
