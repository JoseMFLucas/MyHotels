using RESTfulAPI.DTOs;
using RESTfulAPI.Erros;
using RESTfulAPI.Mappers;
using RESTfulAPI.Repositories;

namespace RESTfulAPI.Services
{
    public class AlojamentoService(
        IAlojamentoRepositorio repositorio,
        ICategoriaRepositorio categorias,
        ITipoAlojamentoRepositorio tipos,
        IModoRepositorio modos) : IAlojamentoService
    {
        public async Task<Resultado<List<AlojamentoDTO>>> ObterTodosAsync(string? texto,
            int? categoriaId, int? tipoId, decimal? precoMax, int? estrelas)
        {
            var lista = await repositorio.PesquisarAsync(texto, categoriaId, tipoId, precoMax, estrelas);
            return Resultado<List<AlojamentoDTO>>.Ok(lista.Select(AlojamentoMapper.ParaDTO).ToList());
        }

        public async Task<Resultado<List<AlojamentoDTO>>> ObterPorCategoriaAsync(int categoriaId)
        {
            var lista = await repositorio.ObterPorCategoriaAsync(categoriaId);
            return Resultado<List<AlojamentoDTO>>.Ok(lista.Select(AlojamentoMapper.ParaDTO).ToList());
        }

        public async Task<Resultado<List<AlojamentoDTO>>> ObterPorTipoAsync(int tipoId)
        {
            var lista = await repositorio.ObterPorTipoAsync(tipoId);
            return Resultado<List<AlojamentoDTO>>.Ok(lista.Select(AlojamentoMapper.ParaDTO).ToList());
        }

        public async Task<Resultado<AlojamentoDTO>> ObterDestaqueAsync()
        {
            var lista = await repositorio.ObterEmDestaqueAsync();

            if (lista.Count == 0)
            {
                // Sem destaques marcados, qualquer alojamento visível serve.
                var visiveis = await repositorio.ObterVisiveisAsync();

                if (visiveis.Count == 0)
                {
                    return Resultado<AlojamentoDTO>.Falha(CodigosErro.NaoEncontrado,
                        "Não há alojamentos disponíveis para mostrar em destaque.");
                }

                return Resultado<AlojamentoDTO>.Ok(
                    AlojamentoMapper.ParaDTO(visiveis[Random.Shared.Next(visiveis.Count)]));
            }

            // RN-05: o destaque é escolhido aleatoriamente.
            return Resultado<AlojamentoDTO>.Ok(
                AlojamentoMapper.ParaDTO(lista[Random.Shared.Next(lista.Count)]));
        }

        public async Task<Resultado<AlojamentoDTO>> ObterPorIdAsync(int id)
        {
            var alojamento = await repositorio.ObterPorIdAsync(id);

            // Os desativados também não se veem escrevendo o endereço à mão.
            if (alojamento is null || !alojamento.Ativo || !alojamento.Visivel
                || alojamento.Categoria is { Ativo: false })
            {
                return Resultado<AlojamentoDTO>.Falha(CodigosErro.NaoEncontrado,
                    $"Não existe nenhum alojamento com o id {id}.");
            }

            return Resultado<AlojamentoDTO>.Ok(AlojamentoMapper.ParaDTO(alojamento));
        }

        public async Task<Resultado<AlojamentoDTO>> CriarAsync(AlojamentoCreateDTO dto)
        {
            var erro = await ValidaChavesAsync(dto);

            if (erro is not null)
            {
                return Resultado<AlojamentoDTO>.Falha(erro.Value.Codigo, erro.Value.Mensagem);
            }

            var alojamento = new Entities.Alojamento();
            AlojamentoMapper.Aplica(dto, alojamento);
            await repositorio.AdicionarAsync(alojamento);

            var criado = await repositorio.ObterPorIdAsync(alojamento.Id);
            return Resultado<AlojamentoDTO>.Criado(AlojamentoMapper.ParaDTO(criado!));
        }

        public async Task<Resultado<AlojamentoDTO>> AtualizarAsync(int id, AlojamentoCreateDTO dto)
        {
            var alojamento = await repositorio.ObterPorIdAsync(id);

            if (alojamento is null)
            {
                return Resultado<AlojamentoDTO>.Falha(CodigosErro.NaoEncontrado,
                    $"Não existe nenhum alojamento com o id {id}.");
            }

            var erro = await ValidaChavesAsync(dto);

            if (erro is not null)
            {
                return Resultado<AlojamentoDTO>.Falha(erro.Value.Codigo, erro.Value.Mensagem);
            }

            AlojamentoMapper.Aplica(dto, alojamento);

            if (!await repositorio.AtualizarAsync(alojamento))
            {
                return Resultado<AlojamentoDTO>.Falha(CodigosErro.ErroInterno,
                    "Não foi possível guardar as alterações.");
            }

            var atualizado = await repositorio.ObterPorIdAsync(id);
            return Resultado<AlojamentoDTO>.Ok(AlojamentoMapper.ParaDTO(atualizado!));
        }

        public async Task<Resultado<AlojamentoDTO>> AlterarDisponibilidadeAsync(int id, bool ativo, bool visivel)
        {
            var alojamento = await repositorio.ObterPorIdAsync(id);

            if (alojamento is null)
            {
                return Resultado<AlojamentoDTO>.Falha(CodigosErro.NaoEncontrado,
                    $"Não existe nenhum alojamento com o id {id}.");
            }

            alojamento.Ativo = ativo;
            alojamento.Visivel = visivel;

            if (!await repositorio.AtualizarAsync(alojamento))
            {
                return Resultado<AlojamentoDTO>.Falha(CodigosErro.ErroInterno,
                    "Não foi possível alterar a disponibilidade.");
            }

            return Resultado<AlojamentoDTO>.Ok(AlojamentoMapper.ParaDTO(alojamento));
        }

        public async Task<Resultado<bool>> ApagarAsync(int id)
        {
            var alojamento = await repositorio.ObterPorIdAsync(id);

            if (alojamento is null)
            {
                return Resultado<bool>.Falha(CodigosErro.NaoEncontrado,
                    $"Não existe nenhum alojamento com o id {id}.");
            }

            // RN-03: um alojamento com reservas nunca é apagado — desativa-se.
            if (await repositorio.TemReservasAsync(id))
            {
                return Resultado<bool>.Falha(CodigosErro.RegraNegocio,
                    "Este alojamento já tem reservas. Desative-o em vez de o apagar.");
            }

            if (!await repositorio.ApagarAsync(id))
            {
                return Resultado<bool>.Falha(CodigosErro.Conflito,
                    "A base de dados recusou apagar este alojamento.");
            }

            return Resultado<bool>.Ok(true);
        }

        /// <summary>
        /// Confirma que as três chaves estrangeiras e a morada existem mesmo,
        /// para o cliente receber 400 em vez de um erro de base de dados.
        /// </summary>
        private async Task<(string Codigo, string Mensagem)?> ValidaChavesAsync(AlojamentoCreateDTO dto)
        {
            if (await categorias.ObterPorIdAsync(dto.CategoriaId) is null)
            {
                return (CodigosErro.DadosInvalidos, "A categoria indicada não existe.");
            }

            if (await tipos.ObterPorIdAsync(dto.TipoAlojamentoId) is null)
            {
                return (CodigosErro.DadosInvalidos, "O tipo de alojamento indicado não existe.");
            }

            var todosModos = await modos.ObterTodosAsync();

            if (todosModos.All(m => m.Id != dto.ModoDisponibilizacaoId))
            {
                return (CodigosErro.DadosInvalidos, "O modo de disponibilização indicado não existe.");
            }

            return null;
        }
    }
}
