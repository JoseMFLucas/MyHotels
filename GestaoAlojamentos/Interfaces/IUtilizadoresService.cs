namespace GestaoAlojamentos.Interfaces
{
    /// <summary>
    /// Atribuir e retirar perfis (ponto 8.B do enunciado):
    /// o Admin gere os Funcionários; o Admin e o Funcionário gerem os Clientes.
    /// </summary>
    public interface IUtilizadoresService
    {
        /// <summary>Os ids de todos os utilizadores que têm este perfil.</summary>
        Task<HashSet<string>> IdsComPerfilAsync(string perfil);

        /// <summary>Atribui ou retira o perfil. Devolve null se correu bem, ou o motivo da recusa.</summary>
        Task<string?> MudaPerfilAsync(string utilizadorId, string perfil, bool atribuir);

        /// <summary>Bloqueia ou desbloqueia a entrada de um funcionário (só o Admin).</summary>
        Task<string?> MudaBloqueioAsync(string utilizadorId, bool bloquear);
    }
}
