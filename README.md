# Sistema de Biblioteca — Prova Substitutiva C# Software Development (3ESPZ)

**Aluno:** Matheus Rezende
**RM:** _(preencher)_
**Curso:** Engenharia de Software — FIAP

API REST em **C# / .NET 8** para cadastrar livros e usuários e controlar empréstimos, com
**Entity Framework Core + MySQL**, injeção de dependência, consultas LINQ e testes com xUnit.

---

## Como rodar

### Pré-requisitos

- [.NET SDK 8](https://dotnet.microsoft.com/download/dotnet/8.0)
- Docker (para subir o MySQL) **ou** um MySQL 8 local
- (opcional) ferramenta do EF: `dotnet tool install --global dotnet-ef`

### Passo a passo

```bash
# 1. Subir o MySQL (usuário root / senha root / banco "biblioteca")
docker compose up -d --wait

# 2. Rodar a API (as migrations são aplicadas automaticamente na inicialização)
dotnet run --project src/Biblioteca.Api

# 3. Abrir o Swagger
#    http://localhost:5080/swagger
```

Sem Docker? Ajuste a connection string `ConnectionStrings:BibliotecaDb` em
`src/Biblioteca.Api/appsettings.json` para o seu MySQL.

### Migrations

A migration inicial (`InitialCreate`) já está em `src/Biblioteca.Api/Migrations`. Para aplicar manualmente
ou criar novas:

```bash
# aplicar no banco
dotnet ef database update --project src/Biblioteca.Api

# criar uma nova migration
dotnet ef migrations add NomeDaMigration --project src/Biblioteca.Api --output-dir Migrations
```

### Testes

```bash
dotnet test
```

Os testes não precisam do MySQL (os de serviço usam o provider InMemory do EF Core).

---

## Estrutura

```
src/Biblioteca.Api
├── Domain/                 Entidades e regras de negócio (Livro, Usuario, Aluno, Professor, Emprestimo)
├── Application/
│   ├── Interfaces/         ILivroRepository, IUsuarioRepository, IEmprestimoRepository, IEmprestimoService
│   ├── Services/           EmprestimoService
│   └── Dtos/               Requests/Responses da API e mapeamentos
├── Infrastructure/
│   ├── Data/               AppDbContext e configurações do EF (Fluent API)
│   └── Repositories/       Implementações dos repositórios (consultas LINQ)
├── Controllers/            Livros, Usuarios, Emprestimos
├── Middleware/             ApiExceptionHandler (exceções -> 400/404)
├── Extensions/             Registro da injeção de dependência
└── Migrations/             Migrations do EF Core (MySQL)
tests/Biblioteca.Tests      Testes xUnit
```

---

## Como cada questão foi atendida

| Questão | Onde está |
|---|---|
| **1 – POO** | `Domain/`: `Livro`, `Emprestimo` e `Usuario` (abstrata). `Aluno` e `Professor` herdam de `Usuario` e sobrescrevem `LimiteEmprestimos` (3 e 5) — polimorfismo. Propriedades com validação nos setters e construtores que garantem objetos válidos. |
| **2 – Interfaces e DI** | `Application/Interfaces/` (`ILivroRepository`, `IEmprestimoService` e auxiliares) com implementações em `Infrastructure/Repositories` e `Application/Services`. Registro em `Extensions/ServiceCollectionExtensions.cs`. |
| **3 – EF Core + MySQL** | `Infrastructure/Data/AppDbContext.cs` + `Configurations/` (Fluent API). `Usuario 1:N Emprestimo` e `Livro 1:N Emprestimo`. Aluno/Professor em uma única tabela (TPH). Migrations em `Migrations/`. Provider: Pomelo. |
| **4 – LINQ** | (a) `LivroRepository.ObterDisponiveisPorAutorAsync` · (b) `LivroRepository.ObterMaisEmprestadosAsync` · (c) `UsuarioRepository.ObterComEmprestimosEmAtrasoAsync` |
| **5 – API assíncrona** | `Controllers/` — tudo com `async/await`; CRUD de livros e `POST /api/emprestimos`. Erros tratados em `Middleware/ApiExceptionHandler`. |
| **6 – Testes** | `tests/Biblioteca.Tests`: limite do Aluno, limite do Professor, empréstimo em atraso (e mais alguns cenários). |

## Regras de negócio

- **Aluno:** até 3 empréstimos ativos, prazo de 14 dias. **Professor:** até 5, prazo de 30 dias.
- Só é possível emprestar se houver exemplar disponível; a devolução repõe o exemplar.
- Empréstimo **em atraso** = não devolvido e com a data prevista já vencida.
- ISBN e e-mail são únicos. Livro com histórico de empréstimos não pode ser excluído.

## Endpoints

| Método | Rota | Descrição | Status |
|---|---|---|---|
| GET | `/api/livros` | Lista livros | 200 |
| GET | `/api/livros/{id}` | Busca livro | 200 / 404 |
| POST | `/api/livros` | Cadastra livro | 201 / 400 |
| PUT | `/api/livros/{id}` | Atualiza livro | 200 / 400 / 404 |
| DELETE | `/api/livros/{id}` | Remove livro | 204 / 400 / 404 |
| GET | `/api/livros/disponiveis?autor=` | Livros disponíveis de um autor (LINQ a) | 200 |
| GET | `/api/livros/mais-emprestados?quantidade=3` | Mais emprestados (LINQ b) | 200 / 400 |
| POST | `/api/usuarios` | Cadastra aluno ou professor | 201 / 400 |
| GET | `/api/usuarios` · `/api/usuarios/{id}` | Consulta usuários | 200 / 404 |
| GET | `/api/usuarios/em-atraso` | Usuários com atraso (LINQ c) | 200 |
| POST | `/api/emprestimos` | Registra empréstimo | 201 / 400 / 404 |
| PUT | `/api/emprestimos/{id}/devolucao` | Registra devolução | 200 / 400 / 404 |
| GET | `/api/emprestimos` · `/api/emprestimos/{id}` | Consulta empréstimos | 200 / 404 |

O arquivo [`requests.http`](requests.http) tem exemplos prontos para testar.
