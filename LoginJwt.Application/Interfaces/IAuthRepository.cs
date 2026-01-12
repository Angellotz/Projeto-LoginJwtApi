using LoginJwt.Domain.Entities;

namespace LoginJwt.Application.Interfaces
{
    public interface IAuthRepository
    {
        Task<bool> EmailExisteAsync(string email);
        Task<bool> UsuarioExisteAsync(string nomeUsuario);
        Task<Usuario?> BuscarPorEmailAsync(string email);
        Task CriarUsuarioAsync(Usuario usuario);
    }
}
