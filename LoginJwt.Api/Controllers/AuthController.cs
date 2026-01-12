using LoginJwt.Application.Dtos;
using LoginJwt.Application.Interfaces;
using LoginJwt.Application.Services.AuthServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LoginJwt.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar([FromBody] UsuarioCriacaoDto dto)
        {
            var resultado = await _authService.Registrar(dto);

            if (!resultado.Status)
                return BadRequest(resultado);

            return Ok(resultado);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(UsuarioLoginDto dto)
        {
            var response = await _authService.Login(dto);

            if (!response.Status)
                return BadRequest(response);

            return Ok(response);
        }
    }
}
