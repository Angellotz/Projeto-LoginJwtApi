using Xunit;
using Moq;
using FluentAssertions;
using LoginJwt.Application.Services.AuthServices;
using LoginJwt.Application.Interfaces;
using LoginJwt.Application.Dtos;
using LoginJwt.Domain.Entities;

public class AuthServiceTests
{
    private readonly Mock<IAuthRepository> _authRepositoryMock;
    private readonly Mock<ISenhaService> _senhaServiceMock;
    private readonly Mock<ITokenService> _tokenServiceMock;
    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        _authRepositoryMock = new Mock<IAuthRepository>();
        _senhaServiceMock = new Mock<ISenhaService>();
        _tokenServiceMock = new Mock<ITokenService>();

        _authService = new AuthService(
            _authRepositoryMock.Object,
            _senhaServiceMock.Object,
            _tokenServiceMock.Object
        );
    }

    [Fact]
    public async Task Registrar_DeveCriarUsuario_QuandoEmailNaoExiste()
    {
        // Arrange
        var dto = new UsuarioCriacaoDto
        {
            Email = "teste@email.com",
            NomeUsuario = "Teste",
            Senha = "123456"
        };

        _authRepositoryMock
            .Setup(r => r.EmailExisteAsync(dto.Email))
            .ReturnsAsync(false);

        byte[] senhaHashFake = new byte[] { 1, 2, 3 };
        byte[] senhaSaltFake = new byte[] { 4, 5, 6 };

        _senhaServiceMock
            .Setup(s => s.CriarSenhaHash(
                It.IsAny<string>(),
                out senhaHashFake,
                out senhaSaltFake
            ));

        // Act
        var resultado = await _authService.Registrar(dto);

        // Assert
        resultado.Status.Should().BeTrue();
        resultado.Mensagem.Should().Contain("Usuário cadastrado com sucesso.");
        _authRepositoryMock.Verify(r => r.CriarUsuarioAsync(It.IsAny<Usuario>()), Times.Once);
    }

    [Fact]
    public async Task Registrar_DeveFalhar_QuandoEmailJaExiste()
    {
        // Arrange
        var dto = new UsuarioCriacaoDto
        {
            Email = "teste@email.com",
            NomeUsuario = "Teste",
            Senha = "123456"
        };

        _authRepositoryMock
            .Setup(r => r.EmailExisteAsync(dto.Email))
            .ReturnsAsync(true);

        // Act
        var resultado = await _authService.Registrar(dto);

        // Assert
        resultado.Status.Should().BeFalse();
        resultado.Mensagem.Should().Contain("Email já cadastrado.");
        _authRepositoryMock.Verify(r => r.CriarUsuarioAsync(It.IsAny<Usuario>()), Times.Never);
    }

    [Fact]
    public async Task Login_DeveFalhar_QuandoUsuarioNaoExiste()
    {
        // Arrange
        var dto = new UsuarioLoginDto
        {
            Email = "inexistente@email.com",
            Senha = "123456"
        };

        _authRepositoryMock
            .Setup(r => r.BuscarPorEmailAsync(dto.Email))
            .ReturnsAsync((Usuario)null);

        // Act
        var resultado = await _authService.Login(dto);

        // Assert
        resultado.Status.Should().BeFalse();
        resultado.Mensagem.Should().Be("Credenciais inválidas.");
        _tokenServiceMock.Verify(t => t.GerarToken(It.IsAny<Usuario>()), Times.Never);
    }

    [Fact]
    public async Task Login_DeveFalhar_QuandoSenhaInvalida()
    {
        // Arrange
        var usuario = new Usuario
        {
            Email = "teste@email.com",
            SenhaHash = new byte[] { 1, 2, 3 },
            SenhaSalt = new byte[] { 4, 5, 6 }
        };

        var dto = new UsuarioLoginDto
        {
            Email = usuario.Email,
            Senha = "senha_errada"
        };

        _authRepositoryMock
            .Setup(r => r.BuscarPorEmailAsync(dto.Email))
            .ReturnsAsync(usuario);

        _senhaServiceMock
            .Setup(s => s.VerificarSenhaHash(dto.Senha, usuario.SenhaHash, usuario.SenhaSalt))
            .Returns(false);

        // Act
        var resultado = await _authService.Login(dto);

        // Assert
        resultado.Status.Should().BeFalse();
        resultado.Mensagem.Should().Be("Credenciais inválidas.");
        _tokenServiceMock.Verify(t => t.GerarToken(It.IsAny<Usuario>()), Times.Never);
    }

    [Fact]
    public async Task Login_DeveRetornarToken_QuandoCredenciaisValidas()
    {
        // Arrange
        var usuario = new Usuario
        {
            Id = 1,
            Email = "teste@email.com",
            SenhaHash = new byte[] { 1, 2, 3 },
            SenhaSalt = new byte[] { 4, 5, 6 }
        };

        var dto = new UsuarioLoginDto
        {
            Email = usuario.Email,
            Senha = "123456"
        };

        _authRepositoryMock
            .Setup(r => r.BuscarPorEmailAsync(dto.Email))
            .ReturnsAsync(usuario);

        _senhaServiceMock
            .Setup(s => s.VerificarSenhaHash(dto.Senha, usuario.SenhaHash, usuario.SenhaSalt))
            .Returns(true);

        _tokenServiceMock
            .Setup(t => t.GerarToken(usuario))
            .Returns("token_fake");

        // Act
        var resultado = await _authService.Login(dto);

        // Assert
        resultado.Status.Should().BeTrue();
        resultado.Mensagem.Should().Contain("sucesso");
        resultado.Dados.Should().Be("token_fake");
        _tokenServiceMock.Verify(t => t.GerarToken(usuario), Times.Once);
    }
}
