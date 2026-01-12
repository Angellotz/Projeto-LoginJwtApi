# 🔐 LoginJwt API

API REST desenvolvida em **.NET 8** para autenticação de usuários utilizando **JWT (JSON Web Token)**, seguindo boas práticas de arquitetura, separação de responsabilidades e testes unitários.

---

## 🚀 Funcionalidades

- ✅ Registro de usuário
- ✅ Login com autenticação JWT
- ✅ Geração de token seguro
- ✅ Validação de credenciais com hash + salt
- ✅ Proteção de rotas com `[Authorize]`
- ✅ Testes unitários cobrindo regras de negócio

---

## 🧱 Arquitetura do Projeto

O projeto segue uma organização inspirada em **Clean Architecture**, separando responsabilidades:

```
LoginJwt
│
├── LoginJwt.API            → Controllers / Endpoints
├── LoginJwt.Application    → Services, DTOs, Interfaces
├── LoginJwt.Domain         → Entidades e regras de domínio
├── LoginJwt.Infrastructure → Repositórios e acesso a dados
├── LoginJwt.Tests          → Testes unitários (xUnit)
```

### 📌 Benefícios dessa abordagem
- Código mais limpo e organizado
- Facilidade para testes unitários
- Baixo acoplamento
- Melhor manutenção e escalabilidade

---

## 🔐 Autenticação

A autenticação é feita via **JWT**, com:

- Geração de token no login
- Validação automática via middleware
- Proteção de endpoints usando `[Authorize]`

---

## 🧪 Testes Unitários

Os testes unitários foram implementados utilizando:

- **xUnit** → Framework de testes
- **Moq** → Mock de dependências
- **FluentAssertions** → Asserções mais legíveis

### 🎯 O que é testado

- Registro de usuário quando o e-mail não existe
- Falha no registro quando o e-mail já está cadastrado
- Validação das regras de negócio no `AuthService`
- Garantia de que o repositório é chamado corretamente

Os testes focam na **camada de Service**, garantindo que a lógica de negócio funcione independentemente de banco de dados ou infraestrutura.

---

## 🛠️ Tecnologias Utilizadas

- C# / .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- JWT (Json Web Token)
- xUnit
- Moq
- FluentAssertions
- Swagger

---

## ▶️ Como Executar o Projeto

1. Clone o repositório:
```bash
git clone https://github.com/Angellotz/Projeto-LoginJwtApi.git
```

2. Restaure os pacotes:
```bash
dotnet restore
```

3. Execute a API:
```bash
dotnet run
```

4. Acesse o Swagger:
```
https://localhost:xxxx/swagger
```

---

## 📌 Próximos Passos (Evolução)

- 🔹 Testes unitários para Login
- 🔹 Testes de integração
- 🔹 Refresh Token
- 🔹 Controle de permissões por perfil
- 🔹 Deploy em ambiente cloud

---

## 👤 Autor

**Angelo Macedo**  
Desenvolvedor .NET em evolução constante 🚀




