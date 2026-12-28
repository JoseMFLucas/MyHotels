using RESTfulAPI.DTOs;
using RESTfulAPI.Entities;
using RESTfulAPI.Erros;
using RESTfulAPI.Mappers;
using RESTfulAPI.Repositories;

namespace RESTfulAPI.Services
{
    public class CategoriaService(ICategoriaRepositorio repositorio) : ICategoriaService
    {
        public async Task<Resultado<List<CategoriaDTO>>> ObterTodasAsync()
        {
            var categorias = await repositorio.ObterTodasAsync();
            return Resultado<List<CategoriaDTO>>.Ok(categorias.Select(CategoriaMapper.ParaDTO).ToList());
        }

        public async Task<Resultado<CategoriaDTO>> ObterPorIdAsync(int id)
        {
            var categoria = await repositorio.ObterPorIdAsync(id);

            if (categoria is null)
            {
                return Resultado<CategoriaDTO>.Falha(CodigosErro.NaoEncontrado,
                    $"Não existe nenhuma categoria com o id {id}.");
            }

            return Resultado<CategoriaDTO>.Ok(CategoriaMapper.ParaDTO(categoria));
        }

        public async Task<Resultado<CategoriaDTO>> CriarAsync(CategoriaCreateDTO dto)
        {
            // RN-01: o nome da categoria é único.
            if (await repositorio.ExisteNomeAsync(dto.Nome))
            {
                return Resultado<CategoriaDTO>.Falha(CodigosErro.Conflito,
                    $"Já existe uma categoria com o nome «{dto.Nome}».");
            }

            var categoria = CategoriaMapper.ParaEntidade(dto);
            await repositorio.AdicionarAsync(categoria);

            return Resultado<CategoriaDTO>.Criado(CategoriaMapper.ParaDTO(categoria));
        }

        public async Task<Resultado<CategoriaDTO>> AtualizarAsync(int id, CategoriaCreateDTO dto)
        {
            var categoria = await repositorio.ObterPorIdAsync(id);

            if (categoria is null)
            {
                return Resultado<CategoriaDTO>.Falha(CodigosErro.NaoEncontrado,
                    $"Não existe nenhuma categoria com o id {id}.");
            }

            if (await repositorio.ExisteNomeAsync(dto.Nome, id))
            {
                return Resultado<CategoriaDTO>.Falha(CodigosErro.Conflito,
                    $"Já existe outra categoria com o nome «{dto.Nome}».");
            }

            CategoriaMapper.Aplica(dto, categoria);

            if (!await repositorio.AtualizarAsync(categoria))
            {
                return Resultado<CategoriaDTO>.Falha(CodigosErro.ErroInterno,
                    "Não foi possível guardar as alterações.");
            }

            return Resultado<CategoriaDTO>.Ok(CategoriaMapper.ParaDTO(categoria));
        }

        public async Task<Resultado<bool>> ApagarAsync(int id)
        {
            var categoria = await repositorio.ObterPorIdAsync(id);

            if (categoria is null)
            {
                return Resultado<bool>.Falha(CodigosErro.NaoEncontrado,
                    $"Não existe nenhuma categoria com o id {id}.");
            }

            // RN-02: não se apaga uma categoria que ainda tenha alojamentos.
            if (await repositorio.TemAlojamentosAsync(id))
            {
                return Resultado<bool>.Falha(CodigosErro.RegraNegocio,
                    "Esta categoria ainda tem alojamentos associados. Mude-os de categoria antes de a apagar.");
            }

            if (!await repositorio.ApagarAsync(id))
            {
                return Resultado<bool>.Falha(CodigosErro.Conflito,
                    "A base de dados recusou apagar esta categoria.");
            }

            return Resultado<bool>.Ok(true);
        }
    }
}
