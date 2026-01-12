using System.Threading.Tasks;
using LoginJwt.Application.Dtos;
using LoginJwt.Application.Dtos.Responses;

namespace LoginJwt.Application.Services.AuthServices
{
    public interface IAuthService
    {
        Task<Response<UsuarioCriacaoDto>> Registrar(UsuarioCriacaoDto usuarioRegistro);
        Task<Response<string>> Login(UsuarioLoginDto dto);
    }
}
