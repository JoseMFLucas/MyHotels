namespace RESTfulAPI.Erros
{
    /// <summary>
    /// Códigos de erro da API. Toda a API responde com o mesmo formato
    /// (ProblemDetails) e com um destes códigos, para que a app cliente
    /// possa tratar os erros sempre da mesma maneira (ficha 6, secção 0.2).
    /// </summary>
    public static class CodigosErro
    {
        public const string NaoEncontrado = "NAO_ENCONTRADO";
        public const string DadosInvalidos = "DADOS_INVALIDOS";
        public const string Conflito = "CONFLITO";
        public const string SemStock = "SEM_STOCK";
        public const string NaoAutorizado = "NAO_AUTORIZADO";
        public const string RegraNegocio = "REGRA_NEGOCIO";
        public const string ErroInterno = "ERRO_INTERNO";
    }

    /// <summary>
    /// Resultado devolvido por todos os Services. Não conhece HTTP: só diz
    /// se correu bem, com que código e com que mensagem em português.
    /// Quem traduz isto em 200/400/404/409 é o Controller.
    /// </summary>
    public class Resultado<T>
    {
        public bool Sucesso { get; init; }
        public string? Codigo { get; init; }
        public string? Mensagem { get; init; }
        public T? Valor { get; init; }

        public static Resultado<T> Ok(T valor) =>
            new() { Sucesso = true, Valor = valor };

        public static Resultado<T> Criado(T valor) =>
            new() { Sucesso = true, Valor = valor };

        public static Resultado<T> Falha(string codigo, string mensagem) =>
            new() { Sucesso = false, Codigo = codigo, Mensagem = mensagem };
    }

    /// <summary>Corpo de erro uniforme devolvido por qualquer endpoint.</summary>
    public class ErroResposta
    {
        public string Codigo { get; set; } = string.Empty;
        public string Mensagem { get; set; } = string.Empty;
        public int Estado { get; set; }
        public string? Detalhe { get; set; }
    }
}
