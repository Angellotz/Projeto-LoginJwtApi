using LoginJwt.Application.Dtos;
using LoginJwt.Application.Dtos.Responses;
using LoginJwt.Application.Interfaces;
using LoginJwt.Domain.Entities;

namespace LoginJwt.Application.Services.AuthServices
{
    public class AuthService(
        IAuthRepository authRepository,
        ISenhaService senhaService,
        ITokenService tokenService
    ) : IAuthService
    {
        public async Task<Response<string>> Login(UsuarioLoginDto dto)
        {
            var resposta = new Response<string>();

            var usuario = await authRepository.BuscarPorEmailAsync(dto.Email);

            if (usuario == null || !senhaService.VerificarSenhaHash(dto.Senha, usuario.SenhaHash, usuario.SenhaSalt))
            {
                resposta.Status = false;
                resposta.Mensagem = "Credenciais inválidas.";
                return resposta;
            }

            var token = tokenService.GerarToken(usuario);

            resposta.Status = true;
            resposta.Mensagem = "Login realizado com sucesso.";
            resposta.Dados = token;

            return resposta;
        }

        public async Task<Response<UsuarioCriacaoDto>> Registrar(UsuarioCriacaoDto dto)
        {
            var resposta = new Response<UsuarioCriacaoDto>();

            try
            {
                if (await authRepository.EmailExisteAsync(dto.Email))
                {
                    resposta.Status = false;
                    resposta.Mensagem = "Email já cadastrado.";
                    return resposta;
                }

                if (await authRepository.UsuarioExisteAsync(dto.NomeUsuario))
                {
                    resposta.Status = false;
                    resposta.Mensagem = "Nome de usuário já existe.";
                    return resposta;
                }

                senhaService.CriarSenhaHash(dto.Senha, out byte[] hash, out byte[] salt);

                var usuario = new Usuario
                {
                    Email = dto.Email,
                    NomeUsuario = dto.NomeUsuario,
                    Cargo = dto.Cargo,
                    SenhaHash = hash,
                    SenhaSalt = salt
                };

                await authRepository.CriarUsuarioAsync(usuario);

                resposta.Status = true;
                resposta.Mensagem = "Usuário cadastrado com sucesso.";
                resposta.Dados = null;

                return resposta;
            }
            catch (Exception ex)
            {
                resposta.Status = false;
                resposta.Mensagem = ex.Message;
                return resposta;
            }
        }
    }
}
