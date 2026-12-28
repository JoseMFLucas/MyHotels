namespace GestaoAlojamentos
{
    /// <summary>
    /// Valores fixos da aplicação, lidos do appsettings.json.
    /// </summary>
    public class AppConfig
    {
        public string NomeAplicacao { get; set; } = "MyHotels — Gestão de Alojamentos";
        public string EmailAdmin { get; set; } = "admin@myhotels.pt";
        public string PasswordAdmin { get; set; } = "Admin@2026";
        public string Moeda { get; set; } = "€";
        public decimal TaxaIVA { get; set; } = 6m;
    }
}
