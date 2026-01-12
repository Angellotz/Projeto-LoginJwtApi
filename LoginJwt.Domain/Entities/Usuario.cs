using LoginJwt.Domain.Enums;

namespace LoginJwt.Domain.Entities
{
    public class Usuario
    { 
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty; 
        public string NomeUsuario { get; set; } = string.Empty; 
        public Cargo Cargo { get; set; }
        public byte[] SenhaHash { get; set; } = Array.Empty<byte>(); 
        public byte[] SenhaSalt { get; set; } = Array.Empty<byte>(); 
        public DateTime DataCriacaoToken { get; set; } = DateTime.Now;
    }
}
