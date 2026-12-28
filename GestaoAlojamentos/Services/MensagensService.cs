using GestaoAlojamentos.Interfaces;

namespace GestaoAlojamentos.Services
{
    public class MensagensService : IMensagensService
    {
        public string? Sucesso { get; private set; }
        public string? Erro { get; private set; }

        public event Action? OnChange;

        public void MostraSucesso(string mensagem)
        {
            Sucesso = mensagem;
            Erro = null;
            OnChange?.Invoke();
        }

        public void MostraErro(string mensagem)
        {
            Erro = mensagem;
            Sucesso = null;
            OnChange?.Invoke();
        }

        public void Limpa()
        {
            Sucesso = null;
            Erro = null;
            OnChange?.Invoke();
        }
    }
}
