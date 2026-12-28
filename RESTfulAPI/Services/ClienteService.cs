using Microsoft.AspNetCore.Identity;
using RESTfulAPI.DTOs;
using RESTfulAPI.Entities;
using RESTfulAPI.Erros;
using RESTfulAPI.Mappers;
using RESTfulAPI.Repositories;
using RESTfulAPI.Data;


namespace RESTfulAPI.Services
{
    /// <summary>
    /// Registo e consulta de Clientes da aplicação pública MyHotels.
    /// Usa o UserManager do Identity (para a password e as regras de conta)
    /// e grava na MESMA tabela AspNetUsers que a Gestão de Alojamentos lê.
    /// </summary>
    public class ClienteService(
        UserManager<ApplicationUser> userManager,
        IClienteRepositorio repositorio,
        AppDbContext contexto) : IClienteService
    {
        public async Task<Resultado<ClienteDTO>> RegistarAsync(ClienteRegistoDTO dto)
        {
            // RN-04: o email é a identificação de conta, não pode repetir-se.
            if (await repositorio.ObterPorEmailAsync(dto.Email) is not null)
            {
                return Resultado<ClienteDTO>.Falha(CodigosErro.Conflito,
                    $"Já existe uma conta com o email {dto.Email}.");
            }

            // RN-21: idade mínima de 18 anos para reservar.
            var idade = DateTime.Today.Year - dto.DataNascimento.Year;

            if (dto.DataNascimento.Date > DateTime.Today.AddYears(-idade))
            {
                idade--;
            }

            if (idade < 18)
            {
                return Resultado<ClienteDTO>.Falha(CodigosErro.RegraNegocio,
                    "É necessário ter pelo menos 18 anos para criar uma conta de Cliente.");
            }

            // A morada de faturação é criada primeiro, para ficar ligada ao utilizador.
            var morada = new Morada
            {
                Rua = dto.Rua,
                Numero = dto.Numero,
                Andar = dto.Andar,
                CodigoPostal = dto.CodigoPostal,
                Localidade = dto.Localidade,
                Pais = string.IsNullOrWhiteSpace(dto.Pais) ? "Portugal" : dto.Pais
            };

            contexto.Moradas.Add(morada);
            await contexto.SaveChangesAsync();

            var utilizador = new ApplicationUser
            {
                UserName = dto.Email,
                Email = dto.Email,
                EmailConfirmed = false,
                NomeCompleto = dto.NomeCompleto,
                NIF = dto.NIF,
                Telemovel = dto.Telemovel,
                Nacionalidade = dto.Nacionalidade,
                DataNascimento = dto.DataNascimento,
                MoradaId = morada.Id,
                // RN-05 do ponto 8: quem se regista fica "Pendente" até aprovação.
                EstadoCliente = false,
                DataRegisto = DateTime.Now
            };

            var resultado = await userManager.CreateAsync(utilizador, dto.Password);

            if (!resultado.Succeeded)
            {
                return Resultado<ClienteDTO>.Falha(CodigosErro.DadosInvalidos,
                    string.Join(" ", resultado.Errors.Select(e => e.Description)));
            }

            await userManager.AddToRoleAsync(utilizador, "Cliente");

            var criado = await repositorio.ObterPorIdAsync(utilizador.Id);
            return Resultado<ClienteDTO>.Criado(ClienteMapper.ParaDTO(criado!));
        }

        public async Task<Resultado<ClienteDTO>> ObterAsync(string id)
        {
            var utilizador = await repositorio.ObterPorIdAsync(id);

            if (utilizador is null)
            {
                return Resultado<ClienteDTO>.Falha(CodigosErro.NaoEncontrado,
                    $"Não existe nenhum cliente com o id {id}.");
            }

            return Resultado<ClienteDTO>.Ok(ClienteMapper.ParaDTO(utilizador));
        }
    }
}
