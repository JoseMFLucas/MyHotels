namespace GestaoAlojamentos.Interfaces
{
    /// <summary>
    /// Mensagens de sucesso e de erro partilhadas pelas páginas.
    /// A página de layout mostra-as no topo, através do componente Aviso.
    /// </summary>
    public interface IMensagensService
    {
        string? Sucesso { get; }
        string? Erro { get; }

        void MostraSucesso(string mensagem);
        void MostraErro(string mensagem);
        void Limpa();

        event Action? OnChange;
    }
}
