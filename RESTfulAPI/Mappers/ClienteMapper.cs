using RESTfulAPI.DTOs;
using RESTfulAPI.Entities;

namespace RESTfulAPI.Mappers
{
    public static class ClienteMapper
    {
        /// <summary>
        /// Nunca devolve a password nem o hash: o ClienteDTO não tem esses campos.
        /// </summary>
        public static ClienteDTO ParaDTO(ApplicationUser u) => new()
        {
            Id = u.Id,
            NomeCompleto = u.NomeCompleto,
            Email = u.Email ?? string.Empty,
            NIF = u.NIF,
            Telemovel = u.Telemovel,
            Nacionalidade = u.Nacionalidade,
            DataNascimento = u.DataNascimento,
            EstadoCliente = u.EstadoCliente,
            EstadoClienteTexto = u.EstadoClienteTexto,
            DataRegisto = u.DataRegisto,
            MoradaFaturacao = u.Morada?.EnderecoCompleto
        };
    }
}
