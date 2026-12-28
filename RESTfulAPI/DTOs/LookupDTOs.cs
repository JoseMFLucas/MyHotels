namespace RESTfulAPI.DTOs
{
    /// <summary>
    /// Tipos e modos servem para preencher as caixas de escolha do frontend
    /// (2.º friso e filtros), por isso vão em DTOs próprios e pequenos.
    /// </summary>
    public class TipoAlojamentoDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public int Capacidade { get; set; }
        public int Estrelas { get; set; }
    }

    public class ModoDisponibilizacaoDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public decimal Desconto { get; set; }
        public bool CancelamentoGratuito { get; set; }
    }
}
