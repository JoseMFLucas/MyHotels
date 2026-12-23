namespace RESTfulAPI.Entities
{
    public class Alojamento
    {
        public int Id { get; set; }
        public string Nome { get; set; } = "";
        public string Descricao { get; set; } = "";

        // Preço de uma noite, em euros, com IVA incluído.
        public decimal PrecoNoite { get; set; }

        // Quantas pessoas cabem.
        public int LotacaoMax { get; set; }

        public int NumeroQuartos { get; set; }
        public int AreaM2 { get; set; }

        // Quantos alojamentos iguais há para reservar (o "stock" do enunciado).
        public int Quantidade { get; set; }

        // Pode ser reservado? (Ativo na gestão e com Quantidade > 0)
        public bool Disponivel { get; set; }

        // De que hotel é, e de que categoria.
        public Referencia Estabelecimento { get; set; } = new();
        public Referencia Categoria { get; set; } = new();

        // As características (Wi-Fi, Vista mar, Ar condicionado...), só com o nome.
        public List<string> Caracteristicas { get; set; } = [];

        public byte[]? Imagem { get; set; }
    }
}
