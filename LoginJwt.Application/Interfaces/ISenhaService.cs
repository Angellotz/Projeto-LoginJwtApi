using LoginJwt.Domain.Entities;

namespace LoginJwt.Application.Interfaces
{
    public interface ISenhaService
    {
        void CriarSenhaHash(string senha, out byte[] senhaHash, out byte[] senhaSalt);

        bool VerificarSenhaHash(string senha, byte[] senhaHash, byte[] senhaSalt);
    }
}
