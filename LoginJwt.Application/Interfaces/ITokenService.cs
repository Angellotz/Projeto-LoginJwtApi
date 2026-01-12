using LoginJwt.Domain.Entities;

namespace LoginJwt.Application.Interfaces
{
    public interface ITokenService
    {
        string GerarToken(Usuario usuario);
    }
}
