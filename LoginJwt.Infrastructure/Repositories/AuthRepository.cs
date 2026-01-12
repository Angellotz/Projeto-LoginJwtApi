using LoginJwt.Domain.Entities;
using LoginJwt.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using LoginJwt.Application.Interfaces;

namespace LoginJwt.Infrastructure.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly AppDbContext _context;

        public AuthRepository(AppDbContext context) => _context = context;

        public async Task<bool> EmailExisteAsync(string email) =>
            await _context.Usuarios.AnyAsync(u => u.Email == email);

        public async Task CriarUsuarioAsync(Usuario nomeUsuario)
        {
            _context.Usuarios.Add(nomeUsuario);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UsuarioExisteAsync(string nomeUsuario) =>
            await _context.Usuarios.AnyAsync(u => u.NomeUsuario == nomeUsuario);

        public async Task<Usuario?> BuscarPorEmailAsync(string email) =>
            await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email);
    }
}
