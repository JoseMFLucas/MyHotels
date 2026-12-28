using Microsoft.AspNetCore.Components.Forms;
using GestaoAlojamentos.Data;
using GestaoAlojamentos.Entities;

namespace GestaoAlojamentos.Interfaces
{
    /// <summary>
    /// Guarda e apaga ficheiros de imagem em wwwroot/img.
    /// Nota (ficha 5, secção 3.0): com interatividade Servidor usa-se o
    /// componente &lt;InputFile&gt; e recebe-se um IBrowserFile, não um IFormFile.
    /// </summary>
    public interface IImagensService
    {
        Task<string> GuardaImagemAsync(IBrowserFile ficheiro, string pasta = "img");
        void ApagaImagem(string? caminhoRelativo);
        string CaminhoCompleto(string caminhoRelativo);
    }
}
