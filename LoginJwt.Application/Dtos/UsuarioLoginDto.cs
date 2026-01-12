using System.ComponentModel.DataAnnotations;

namespace LoginJwt.Application.Dtos
{
    public class UsuarioLoginDto
    {
        [Required(ErrorMessage = "O email é obrigatório."), EmailAddress(ErrorMessage = "Email inválido")]
        public required string Email { get; set; }

        [Required(ErrorMessage = "A senha é obrigatória.")]
        public required string Senha { get; set; }
    }
}
