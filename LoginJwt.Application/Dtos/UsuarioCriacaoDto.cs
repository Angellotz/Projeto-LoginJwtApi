using System.ComponentModel.DataAnnotations;
using LoginJwt.Domain.Enums;

namespace LoginJwt.Application.Dtos
{
    public class UsuarioCriacaoDto
    {
        [Required(ErrorMessage = "O nome de usuário é obrigatório.")]
        public string NomeUsuario { get; set; } = string.Empty;

        [Required(ErrorMessage = "O email é obrigatório."), EmailAddress(ErrorMessage = "Email inválido")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "A senha é obrigatória.")]
        public string Senha { get; set; } = string.Empty;

        [Compare("Senha", ErrorMessage = "As senhas não coincidem")]
        public string ConfirmacaoSenha { get; set; } = string.Empty;

        [Required(ErrorMessage = "O cargo é obrigatório.")]
        public Cargo Cargo { get; set; }
    }
}
