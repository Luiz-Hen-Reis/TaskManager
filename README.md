# TaskManager API

API REST para gerenciamento de tarefas operacionais, desenvolvida em ASP.NET Core (.NET 8) com foco em boas práticas, organização por camadas e preparada para alto volume de dados.

---

## Tecnologias e Pacotes

| Pacote | Versão | Uso |
|---|---|---|
| .NET | 8.0 | Framework principal |
| Microsoft.EntityFrameworkCore | 8.0.25 | ORM |
| Pomelo.EntityFrameworkCore.MySql | 8.0.3 | Driver MySQL |
| Microsoft.EntityFrameworkCore.Design | 8.0.25 | Migrations |
| Microsoft.EntityFrameworkCore.Tools | 8.0.25 | CLI de migrations |
| AutoMapper | latest | Mapeamento entre camadas |
| FluentValidation | latest | Validação de requests |
| Swashbuckle.AspNetCore | 6.6.2 | Documentação Swagger |
| xUnit | latest | Testes unitários |
| Moq | latest | Mock de dependências |
| FluentAssertions | latest | Assertions legíveis |
| Bogus | latest | Geração de dados falsos nos testes |

---

## Arquitetura

O projeto segue os princípios de **Clean Architecture**, separando responsabilidades em camadas independentes.

```
src/
├── TaskManager.API             # Controllers, filtros, configuração do pipeline
├── TaskManager.Application     # Use Cases, AutoMapper, validações, extensões
├── TaskManager.Communication   # Contratos de entrada e saída (Requests/Responses)
├── TaskManager.Domain          # Entidades, Enums, Interfaces de repositório
├── TaskManager.Exceptions      # Exceções customizadas e mensagens de erro
├── TaskManager.Infra           # DbContext, Repositórios, Migrations
tests/
├── CommonTestUtilities         # Builders, factories e utilitários de teste
├── UseCases.Tests              # Testes dos Use Cases
└── Validators.Tests            # Testes dos Validators
```

### Responsabilidade de cada camada

**API** — recebe as requisições HTTP, chama os use cases e retorna as respostas. Não contém regras de negócio.

**Application** — orquestra as regras de negócio. Contém os use cases, validações com FluentValidation, mapeamentos com AutoMapper e extensões utilitárias.

**Communication** — define os contratos da API (DTOs). Independente do Domain, evitando acoplamento entre a API e o domínio interno.

**Domain** — núcleo da aplicação. Contém as entidades, enums e interfaces de repositório. Não depende de nenhuma outra camada.

**Exceptions** — exceções customizadas do domínio e mensagens de erro centralizadas.

**Infra** — implementação concreta dos repositórios, DbContext e Migrations. Depende apenas do Domain.

---

## Testes

O projeto conta com **62 testes unitários** distribuídos entre duas suites:

| Suite | Cobertura |
|---|---|
| `UseCases.Tests` | Register, GetAllPaged, GetById, Update, Delete |
| `Validators.Tests` | RegisterTaskValidator, UpdateTaskValidator |

Os testes cobrem cenários de sucesso, validações de entrada, regras de negócio e casos de erro como ID inválido e tarefa não encontrada. Mocks são feitos com **Moq** e dados de teste gerados com **Bogus**.

```bash
dotnet test
```

---

## Como Executar

### ✅ Recomendado: Docker

A forma mais simples de executar o projeto é via Docker Compose — sem necessidade de instalar MySQL localmente ou configurar connection strings.

**Pré-requisitos:**
- [Docker](https://www.docker.com/get-started) instalado

**Suba os containers:**
```bash
docker-compose up --build
```

Isso irá:
1. Criar o container do MySQL com o banco `taskmanager`
2. Aguardar o banco estar saudável (healthcheck)
3. Buildar e iniciar a API
4. Aplicar as migrations automaticamente

A API e o Swagger estarão disponíveis em:
```
http://localhost:8080/swagger
```

**Parar os containers:**
```bash
docker-compose down
```

**Parar e remover os volumes (dados do banco):**
```bash
docker-compose down -v
```

---

### Execução manual (sem Docker)

**Pré-requisitos:**
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8)
- MySQL rodando localmente

**Configure a connection string** no `appsettings.Development.json` do projeto `TaskManager.API`:

```json
{
  "ConnectionStrings": {
    "Connection": "Server=localhost;Database=taskmanager;User=root;Password=suasenha;"
  }
}
```

**Restaurar dependências:**
```bash
dotnet restore
```

**Rodar a API:**
```bash
dotnet run --project .\src\TaskManager.API\
```

> As migrations são aplicadas automaticamente na inicialização da aplicação via `Database.Migrate()`.

---

## Endpoints

### POST /api/tasks
Cria uma nova tarefa.

**Body:**
```json
{
  "title": "Minha tarefa",
  "description": "Descrição opcional"
}
```

**Respostas:**
- `201 Created` — tarefa criada com sucesso
- `400 Bad Request` — título não informado

---

### GET /api/tasks
Retorna a lista de tarefas de forma paginada.

**Query params:**
| Parâmetro | Tipo | Padrão | Descrição |
|---|---|---|---|
| page | int | 1 | Número da página |
| limit | int | 10 | Itens por página |
| status | string | null | Filtro: `PENDING`, `IN_PROGRESS`, `DONE` |

**Respostas:**
- `200 OK` — lista de tarefas (pode ser vazia)

---

### GET /api/tasks/{id}
Retorna os dados completos de uma tarefa.

**Respostas:**
- `200 OK` — dados da tarefa
- `404 Not Found` — tarefa não encontrada

---

### PATCH /api/tasks/{id}
Atualiza título, descrição ou status de uma tarefa. Todos os campos são opcionais.

**Body:**
```json
{
  "title": "Novo título",
  "description": "Nova descrição",
  "status": "IN_PROGRESS"
}
```

**Respostas:**
- `204 No Content` — tarefa atualizada
- `400 Bad Request` — validação ou regra de negócio violada
- `404 Not Found` — tarefa não encontrada

---

### DELETE /api/tasks/{id}
Remove uma tarefa.

**Respostas:**
- `204 No Content` — removida com sucesso
- `404 Not Found` — tarefa não encontrada

---

## Fluxo de Status

```
Pending → InProgress → Done
```

- Toda tarefa é criada com status `Pending`
- Não é permitido regredir ou pular etapas
- Tarefas com status `Done` não podem ser alteradas

---

## Decisões Técnicas

**Paginação normalizada** — valores inválidos de `page` e `limit` (zero ou negativos) são normalizados silenciosamente para `1` e `10` respectivamente.

**Status como string nos endpoints** — recebidos como `string` e convertidos manualmente, evitando a resposta de erro padrão do ASP.NET Core para enums inválidos.

**`AsNoTracking` em queries de leitura** — todas as consultas de leitura usam `AsNoTracking()` para melhor performance em cenários de alto volume.

**Repositórios separados por responsabilidade** — `ITasksReadOnlyRepository`, `ITasksWriteOnlyRepository` e `ITasksUpdateOnlyRepository` seguindo o princípio de segregação de interfaces (ISP).

**Tarefas `Done` são completamente imutáveis** — o documento restringe apenas alterações de status para tarefas finalizadas, porém optamos por bloquear qualquer tipo de alteração (título e descrição inclusos), tratando tarefas encerradas como registros de auditoria imutáveis.

**Tarefas `Done` podem ser removidas** — o documento especifica apenas restrição de atualização para tarefas finalizadas, não de remoção.

**Tratamento global de exceções** — todas as exceções são capturadas por um `ExceptionFilter` global, garantindo respostas de erro consistentes em todos os endpoints.

---

## Possíveis Evoluções

**Internacionalização (i18n)** — implementar um middleware de cultura (`RequestLocalizationMiddleware`) para detectar o idioma do cliente via header `Accept-Language` e retornar as mensagens de erro do `ResourceErrorMessages` no idioma correspondente. O `ResourceErrorMessages` já está centralizado, o que facilita a adição de novos arquivos de recursos por idioma (`.resx`) sem alterar a lógica de negócio.

**Soft Delete** — ao invés de remover fisicamente os registros, adicionar um campo `DeletedAt` na entidade `TaskItem` e filtrar automaticamente os registros deletados nas queries via query filter global do EF Core, preservando o histórico e permitindo auditoria:

```csharp
modelBuilder.Entity<TaskItem>().HasQueryFilter(t => t.DeletedAt == null);
```

---

## Checklist do Desafio

### Definição de Pronto (DoD)
- [x] API implementada em ASP.NET Core (.NET 8)
- [x] Endpoints de criação, consulta, atualização e remoção funcionando
- [x] Regras de negócio respeitadas em todos os cenários
- [x] Paginação implementada na listagem de tarefas
- [x] Mensagens de erro retornadas de forma clara e consistente
- [x] Projeto documentado com instruções de execução no README

### Cenários de Teste
- [x] Criação de tarefa sem título → sistema bloqueia e retorna mensagem de validação
- [x] Criação de tarefa válida → sistema cria tarefa com status Pending
- [x] Consulta de tarefas com grande volume → sistema retorna dados paginados
- [x] Consulta por status → sistema retorna apenas tarefas do status informado
- [x] Atualização de status seguindo o fluxo permitido → sistema aceita
- [x] Tentativa de regressão ou salto de status → sistema bloqueia a operação
- [x] Remoção de tarefa existente → sistema remove com sucesso
- [x] Remoção de tarefa inexistente → sistema retorna mensagem adequada
