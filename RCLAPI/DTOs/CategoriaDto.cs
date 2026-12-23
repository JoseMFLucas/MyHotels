namespace RCLAPI.DTOs;

// Uma categoria de alojamento (Quarto, Suite, Apartamento...), como vai chegar de GET /api/categorias.
public class CategoriaDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";

    // A posição nas listagens: a mais baixa aparece primeiro.
    public int Ordem { get; set; }

    public byte[]? Imagem { get; set; }
}
