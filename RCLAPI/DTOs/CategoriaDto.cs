namespace RCLAPI.DTOs;

// Uma categoria (Hotel, Aparthotel...), de GET /api/Categorias,
// ou um tipo de alojamento, a subcategoria (Suite, Apartamento T1...), de GET /api/lookups/tipos.
// Para os filtros bastam o id e o nome; o resto do JSON é ignorado.
public class CategoriaDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
}
