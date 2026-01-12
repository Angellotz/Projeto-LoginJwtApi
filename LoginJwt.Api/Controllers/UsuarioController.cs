using LoginJwt.Application.Dtos.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LoginJwt.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsuarioController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetUsuario()
        {
            var response = new Response<string>
            {
                Status = true,
                Mensagem = "Acesso autorizado!",
                Dados = null
            };
            
            return Ok(response);
        }
    }
}