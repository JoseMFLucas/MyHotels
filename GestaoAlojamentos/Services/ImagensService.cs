using GestaoAlojamentos.Interfaces;
using Microsoft.AspNetCore.Components.Forms;

namespace GestaoAlojamentos.Services
{
    /// <summary>
    /// Implementação de <see cref="IImagensService"/> sobre a pasta wwwroot.
    /// Devolve sempre caminhos relativos ("img/nome.jpg"), que são os que ficam
    /// gravados em <c>Alojamento.ImagemUrl</c> e <c>Categoria.ImagemUrl</c>.
    /// </summary>
    public class ImagensService(IWebHostEnvironment ambiente) : IImagensService
    {
        private const long TamanhoMaximo = 2 * 1024 * 1024; // 2 MB

        public async Task<string> GuardaImagemAsync(IBrowserFile ficheiro, string pasta = "img")
        {
            var pastaFisica = Path.Combine(ambiente.WebRootPath, pasta);

            if (!Directory.Exists(pastaFisica))
            {
                Directory.CreateDirectory(pastaFisica);
            }

            // Nome único: evita que dois ficheiros com o mesmo nome se sobreponham.
            var extensao = Path.GetExtension(ficheiro.Name);
            var nome = $"{Guid.NewGuid():N}{extensao}";
            var destino = Path.Combine(pastaFisica, nome);

            await using var origem = ficheiro.OpenReadStream(TamanhoMaximo);
            await using var saida = File.Create(destino);
            await origem.CopyToAsync(saida);

            return $"{pasta}/{nome}";
        }

        public void ApagaImagem(string? caminhoRelativo)
        {
            if (string.IsNullOrWhiteSpace(caminhoRelativo))
            {
                return;
            }

            // Nao apagar as imagens de exemplo, que vivem no mesmo sitio.
            if (caminhoRelativo.StartsWith("img/alojamento-", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            var caminhoFisico = Path.Combine(
                ambiente.WebRootPath,
                caminhoRelativo.Replace('/', Path.DirectorySeparatorChar));

            if (File.Exists(caminhoFisico))
            {
                File.Delete(caminhoFisico);
            }
        }

        public string CaminhoCompleto(string caminhoRelativo) =>
            Path.Combine(ambiente.WebRootPath,
                caminhoRelativo.Replace('/', Path.DirectorySeparatorChar));
    }
}
