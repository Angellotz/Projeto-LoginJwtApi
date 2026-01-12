using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using LoginJwt.Application.Interfaces;

namespace LoginJwt.Application.Services.AuthServices
{
    public class SenhaService : ISenhaService
    {
        public SenhaService(IConfiguration config) { }

        public void CriarSenhaHash(string senha, out byte[] hash, out byte[] salt)
        {
            using var hmac = new HMACSHA512();
            salt = hmac.Key;
            hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(senha));
        }

        public bool VerificarSenhaHash(string senha, byte[] hash, byte[] salt)
        {
            using var hmac = new HMACSHA512(salt);
            var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(senha));
            return computedHash.SequenceEqual(hash);
        }
    }
}
