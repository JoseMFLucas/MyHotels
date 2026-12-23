using System.ComponentModel.DataAnnotations;

namespace RESTfulAPI.Entities;

public class Categoria
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";

    // A posição nas listagens: a mais baixa aparece primeiro.
    public int Ordem { get; set; }

    public byte[]? Imagem { get; set; }
}
