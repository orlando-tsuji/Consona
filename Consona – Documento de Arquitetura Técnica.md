# Consona – Documento de Arquitetura Técnica
**Versão:** 0.4 — Atualização de 01/10/2026

---

# 1. Objetivo

Este documento descreve a arquitetura técnica adotada para o projeto **Consona**, registrando as decisões arquiteturais tomadas durante o desenvolvimento do sistema.

Diferentemente do documento de visão do produto, este documento tem como objetivo documentar **como o sistema foi implementado**, quais tecnologias foram adotadas e os motivos das principais decisões técnicas.

Este documento deverá evoluir juntamente com o projeto.

---

# 2. Visão Geral da Arquitetura

O Consona é desenvolvido utilizando uma arquitetura em camadas baseada nos princípios da **Clean Architecture**, promovendo separação de responsabilidades, baixo acoplamento e alta manutenibilidade.

```text
Frontend (planejado) → API → Application → Domain
                       │          ↑          ↑
                       └──── Infrastructure ─┘
                                  │
                              SQL Server
```

As setas entre projetos representam dependências. Infrastructure implementa os contratos da Application e usa as entidades do Domain; Domain não depende de Infrastructure. O frontend consome a API por HTTPS/JSON.

Cada camada possui responsabilidades bem definidas.

---

# 3. Tecnologias

## Backend

- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- ASP.NET Core Identity

## Banco de Dados

- SQL Server

## Frontend (Planejado)

- React
- Vite
- TypeScript

## Hospedagem (Planejada)

- Azure Static Web Apps (Frontend)
- Azure App Service (Backend)
- Azure SQL Database
- Azure Blob Storage (Partituras e documentos)

---

# 4. Estrutura da Solution

```
Consona.slnx

Consona.Api
Consona.Application
Consona.Domain
Consona.Infrastructure
Consona.Tests (planejado)
```

## Responsabilidade de cada projeto

### Consona.Api

- Controllers
- Configuração da aplicação
- Middleware
- Autenticação
- Exposição da API

### Consona.Application

- Casos de uso
- DTOs
- Interfaces
- Validações de aplicação

### Consona.Domain

- Entidades
- Regras de negócio
- Enums
- Value Objects (futuro)
- Exceções de domínio

### Consona.Infrastructure

- Entity Framework Core
- Identity
- SQL Server
- Persistência
- Repositórios
- Serviços externos

### Consona.Tests (planejado)

- Testes unitários
- Testes de integração

---

# 5. Modelo de Domínio

## Entidades implementadas

### Person

Representa uma pessoa cadastrada no sistema.

Responsável pelos dados pessoais e, conforme a decisão do ADR-005, pela divisão organizacional da pessoa na BSGI. A transferência de Division para Person está pendente de implementação.

Não possui responsabilidade sobre autenticação.

---

### Member

Representa a participação da pessoa na orquestra. Conforme o ADR-005, cada Person poderá ter no máximo um Member; funções administrativas serão responsabilidades dessa mesma participação.

Responsabilidades:

- Status
- Instrumento
- Naipe

---

### Instrument

Representa um instrumento musical.

Exemplos:

- Violino
- Viola
- Violoncelo
- Flauta

---

### Naipe

Representa o agrupamento musical da orquestra.

Exemplos:

- Cordas
- Madeiras
- Metais
- Percussão

---

# 6. Persistência

O projeto utiliza Entity Framework Core.

Cada entidade possui sua configuração separada utilizando:

```
IEntityTypeConfiguration<T>
```

As configurações ficam localizadas em:

```
Infrastructure
└── Persistence
    └── Configurations
```

O DbContext utiliza:

```
ApplyConfigurationsFromAssembly(...)
```

permitindo que novas configurações sejam registradas automaticamente.

---

# 7. Autenticação

A infraestrutura de identidade está configurada com ASP.NET Core Identity. Login, emissão e validação de JWT, recuperação de senha e autorização por perfis ainda estão planejados.

Foi adotada a utilização de:

- ApplicationUser
- UserManager
- RoleManager
- Entity Framework Stores

Optou-se por não utilizar os endpoints automáticos do Identity (`MapIdentityApi()`), permitindo que a API possua endpoints próprios e siga a arquitetura definida para o projeto.

A funcionalidade de autenticação e autorização será implementada na Sprint 3, depois dos casos de uso de Members.

---

# 8. Arquitetura de Dados

Separação entre domínio e autenticação.

```
ApplicationUser
        │
        ▼
Person
        │
        ▼
Member
        │
 ┌──────┴────────┐
 ▼               ▼
Instrument     Naipe
```

Essa separação evita que o domínio dependa diretamente da infraestrutura de autenticação.

---

# 9. Convenções Adotadas

- Entidades com construtor privado para materialização pelo Entity Framework.
- Construtores públicos garantem estado inicial válido.
- Setters privados.
- Alterações de estado realizadas por métodos da entidade.
- Configuração do EF Core separada das entidades.
- Classes de domínio independentes do Entity Framework.
- Utilização de `Guid` como chave primária.

---

# 10. Architecture Decision Records (ADR)

## ADR-001

**Título**

Separação entre ApplicationUser e Person.

**Decisão**

A autenticação será responsabilidade do ASP.NET Core Identity (`ApplicationUser`).

Os dados de negócio serão representados pela entidade `Person`.

**Motivação**

Reduzir o acoplamento entre infraestrutura e domínio.

---

## ADR-002

**Título**

Não utilizar MapIdentityApi().

**Decisão**

Os endpoints de autenticação serão implementados manualmente.

**Motivação**

Maior controle da API e aderência à Clean Architecture.

---

## ADR-003

**Título**

Configuração das entidades utilizando IEntityTypeConfiguration.

**Decisão**

Todas as configurações do Entity Framework serão separadas das entidades do domínio.

**Motivação**

Manter o Domain livre de dependências de infraestrutura.

---

## ADR-004

**Título**

Hospedagem da solução na plataforma Microsoft Azure.

**Decisão**

Adotar Azure como plataforma principal de hospedagem.

**Arquitetura prevista**

- Azure Static Web Apps
- Azure App Service
- Azure SQL Database
- Azure Blob Storage

---

## ADR-005

**Título**

Divisão organizacional em Person e participação única na orquestra.

**Data:** 01/10/2026.

**Status:** Aceito. Alterações de domínio, contratos, mapeamento e banco pendentes de implementação.

**Contexto**

O Consona atende à gestão de grupos horizontais da BSGI, com o MVP concentrado na orquestra. A divisão representa uma classificação organizacional relacionada a idade e gênero, e pertence à pessoa. No escopo definido, uma pessoa participa de apenas um grupo. Todos os integrantes da orquestra são músicos e podem acumular funções administrativas.

A hipótese anterior de criar um Member separado para cada função administrativa fica descartada. A existência de múltiplas funções não implica múltiplas participações.

**Decisão**

- Preservar o conceito de divisão organizacional e transferir a propriedade Division de Member para Person, com sua validação e persistência. O nome proposto para o enum é Division, substituindo MemberDivision.
- Adotar a relação Person 1 → 0..1 Member: uma pessoa pode ser cadastrada antes de integrar a orquestra; cada Member pertence obrigatoriamente a uma Person.
- Manter InstrumentId e NaipeId obrigatórios em Member. Cada participação terá um instrumento e um naipe no MVP.
- Representar funções administrativas como zero ou várias responsabilidades da mesma participação. Sua estrutura de armazenamento será definida posteriormente; este ADR não cria uma nova entidade ou enum para elas.
- Separar funções de negócio das permissões de acesso. Uma função administrativa não concede automaticamente privilégios de administrador no Identity.
- Não criar participações adicionais para representar retorno após desligamento. As regras de reativação e histórico serão detalhadas antes dessa funcionalidade.

**Motivação**

Manter a divisão junto aos dados da pessoa evita atribuir ao vínculo musical uma característica da organização. Uma única participação preserva a identidade do músico enquanto ele acumula responsabilidades, sem duplicar instrumento, naipe e status em registros paralelos.

**Consequências e implementação planejada**

1. Ajustar Person, seu construtor e métodos de alteração para receber e validar Division, rejeitando valores fora do enum. Atualizar DTOs, casos de uso, consultas e PersonConfiguration.
2. Remover Division de Member, de seu construtor e de MemberConfiguration. CreateMember receberá PersonId, InstrumentId e NaipeId; a divisão será obtida pela pessoa relacionada.
3. Configurar a relação um para um no EF Core e garantir unicidade de Member.PersonId no banco, sem exigir a criação de Member ao cadastrar Person.
4. Em CreateMember, verificar se pessoa, instrumento e naipe existem e se a pessoa já possui Member. Duplicidade deve produzir ConflictException e resposta HTTP 409. A restrição no banco também deve proteger gravações concorrentes, com tradução específica da violação de unicidade.
5. Criar uma nova migration após ajustar o modelo. Antes de remover a coluna de Members, transferir os valores de divisão existentes para Persons.
6. Verificar previamente se existem múltiplos Members para a mesma Person ou divisões conflitantes. A conciliação desses registros exige uma regra explícita, sem descartar dados automaticamente. Para pessoas sem Member, definir como obter a divisão correta antes de tornar a nova coluna obrigatória; não atribuir uma divisão arbitrária como padrão.
7. Validar cadastro de pessoa sem Member, criação da primeira participação, rejeição de uma segunda participação e obrigatoriedade de instrumento e naipe, além da preservação dos dados na migration.

**Escopo e alternativas descartadas**

Não adotar Person 1:N Member para funções administrativas nem tornar instrumento e naipe opcionais para esses músicos. A participação em vários grupos e os grupos sem atividade musical estão fora desta decisão e exigiriam nova revisão do modelo.

---
# 11. Estado da implementação em 30/09/2026

Este retrato registra a revisão de 30/09/2026. O ADR-005, aceito em 01/10/2026, descreve a evolução planejada e não significa que ela já foi aplicada ao código ou banco.

## Organização e persistência

A Application está organizada por feature: Persons, Instruments e Naipes, cada uma com contratos de repositório, DTOs e casos de uso. Implementações dos repositórios ficam na Infrastructure.

IUnitOfWork está em Application/Abstractions/Persistence. ConsonaDbContext implementa CommitAsync por meio de SaveChangesAsync. O registro scoped resolve a mesma instância de contexto usada pelos repositórios. Casos de uso de escrita coordenam a inclusão e o commit; consultas não precisam confirmar alterações.

Person, Member, Instrument e Naipe possuem entidades e configurações EF Core. As migrations InitialIdentity e AddMembersStructure compõem a base existente. Member usa PersonId, InstrumentId, NaipeId e MemberDivision; não há MemberInstrument no MVP atual. O desenho inicial do produto com múltiplos instrumentos por vínculo fica substituído, para esta etapa, por um instrumento por Member.

A associação ApplicationUser–Person no diagrama anterior representa a intenção arquitetural; sua implementação será revisada na Sprint 3. A convenção de setters privados ainda precisa ser aplicada a Naipe.Name.

## Endpoints implementados no código

| Feature | Cadastro | Listagem | Consulta individual |
|---|---|---|---|
| Persons | POST /api/persons | GET /api/persons | GET /api/persons/{id} |
| Instruments | POST /api/instruments | GET /api/instruments | GET /api/instruments/{id} |
| Naipes | POST /api/naipes | GET /api/naipes | GET /api/naipes/{id} |

Os novos endpoints de Naipes foram informados como criados e revisados estaticamente. A execução dos cenários HTTP abaixo ainda precisa ser verificada antes do fechamento da etapa. CreateMember e endpoints de Members permanecem pendentes.

## Tratamento de erros

GlobalExceptionHandler implementa IExceptionHandler na API. RequestValidationException resulta em 400, ConflictException em 409 e exceções não mapeadas em 500. A resposta usa ProblemDetails e traceId; falhas inesperadas são registradas no log sem expor seus detalhes ao cliente. AddProblemDetails, AddExceptionHandler e UseExceptionHandler estão registrados.

A convenção de listagem é 200 com uma coleção, inclusive vazia. Busca individual inexistente retorna 404. Respostas produzidas diretamente pelo controller não dependem de uma exceção.

## Ajustes e verificações pendentes

- Corrigir a mensagem de duplicidade em CreateNaipesServices: ela ainda menciona instrumento.
- Corrigir o Location do POST de Naipes e Instruments para usar uma rota iniciada por / ou geração de URL pela ação de consulta individual.
- Restringir o setter de Naipe.Name e padronizar os membros dos DTOs C# em PascalCase.
- Validar nomes com mais de 100 caracteres antes da persistência, conforme o limite de NaipeConfiguration.
- O índice único de Naipe.Name já está configurado. Traduzir a violação de unicidade em gravações concorrentes para conflito; a consulta prévia de existência não garante isso sozinha.
- Verificar cadastro 201, nome vazio 400, duplicidade 409, consulta inexistente 404 e listagem vazia 200 com [].
- Implementar o ADR-005 antes de CreateMember: transferir Division para Person e impor unicidade a Member.PersonId. A regra de participação única está definida; a alteração de persistência permanece pendente.

# 12. Decisões complementares

- Application organizada por feature, com IUnitOfWork transversal e repositórios implementados na Infrastructure.
- Tratamento centralizado de exceções na API, mantendo a Application independente de HTTP.
- Autenticação e perfis transferidos para a Sprint 3 após Members; o Identity já configurado permanece como infraestrutura entregue.
- Consona será um produto de código fechado. Repositório privado e nenhuma licença de código aberto por enquanto.
- O .gitignore exclui resultados de compilação, dependências do frontend e configurações locais. Arquivos removidos do índice continuam em commits anteriores.

# 13. Roadmap técnico revisado

| Sprint | Escopo | Estado |
|---|---|---|
| 1 | Estrutura do backend, EF Core, SQL Server, infraestrutura Identity e migrations iniciais | Base de backend implementada; frontend não considerado concluído |
| 2 | Persons, Instruments, Naipes, Members, DTOs, validações e primeiras verificações automatizadas | Em andamento; aplicar ADR-005 antes de CreateMember |
| 3 | Login, JWT, recuperação de senha, perfis, bloqueio de usuários inativos e proteção dos endpoints | Planejada |
| 4 | Eventos, convocações, respostas e painel de confirmações | Planejada |
| 5 | Obras, compositores, movimentos e repertórios | Planejada |
| 6 | Upload, partes por instrumento, versões e download protegido | Planejada |
| 7 | Presença, notificações, auditoria e ajustes finais | Planejada |

O frontend React + Vite permanece planejado e deve acompanhar as entregas funcionais; a criação dos endpoints não conclui as telas nem as histórias completas do MVP.

## Próximo passo didático

Primeiro aplicar o ADR-005: mover Division para Person, ajustar contratos e mapeamentos e revisar a migration para preservar os dados. Depois construir IMemberRepository e CreateMember, recebendo PersonId, InstrumentId e NaipeId. O caso de uso verificará as referências e a ausência de uma participação existente, criará Member e confirmará pelo IUnitOfWork. Em seguida, implementar listagem e consulta individual de membros, incluindo a consulta de membros ativos prevista no backlog.

# Histórico de versões

| Versão | Data | Alterações |
|---|---|---|
| 0.1 | Agosto/2026 | Documento inicial de arquitetura. |
| 0.2 | Conversa anterior | Versão DOCX mencionada no histórico; arquivo não disponível nesta cópia local para comparação. |
| 0.3 | 30/09/2026 | Atualização da fonte Markdown: features e endpoints atuais, tratamento de erros, pendências de revisão, código fechado e sprints reorganizadas. |
| 0.4 | 01/10/2026 | ADR-005 aceito: divisão em Person, participação única na orquestra, funções administrativas na mesma participação e plano de migração dos dados. Implementação pendente. |
