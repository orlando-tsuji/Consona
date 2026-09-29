# Consona – Documento de Arquitetura Técnica
**Versão:** 0.1 (Inicial)

---

# 1. Objetivo

Este documento descreve a arquitetura técnica adotada para o projeto **Consona**, registrando as decisões arquiteturais tomadas durante o desenvolvimento do sistema.

Diferentemente do documento de visão do produto, este documento tem como objetivo documentar **como o sistema foi implementado**, quais tecnologias foram adotadas e os motivos das principais decisões técnicas.

Este documento deverá evoluir juntamente com o projeto.

---

# 2. Visão Geral da Arquitetura

O Consona é desenvolvido utilizando uma arquitetura em camadas baseada nos princípios da **Clean Architecture**, promovendo separação de responsabilidades, baixo acoplamento e alta manutenibilidade.

```
Frontend (React + Vite)
            │
HTTPS / JSON
            │
ASP.NET Core API
            │
Application
            │
Domain
            │
Infrastructure
            │
SQL Server
```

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
Consona.sln

Consona.Api
Consona.Application
Consona.Domain
Consona.Infrastructure
Consona.Tests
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

### Consona.Tests

- Testes unitários
- Testes de integração

---

# 5. Modelo de Domínio

## Entidades implementadas

### Person

Representa uma pessoa cadastrada no sistema.

Responsável apenas pelos dados pessoais.

Não possui responsabilidade sobre autenticação.

---

### Member

Representa o vínculo da pessoa com a organização.

Responsabilidades:

- Tipo de vínculo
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

A autenticação utiliza ASP.NET Core Identity.

Foi adotada a utilização de:

- ApplicationUser
- UserManager
- RoleManager
- Entity Framework Stores

Optou-se por não utilizar os endpoints automáticos do Identity (`MapIdentityApi()`), permitindo que a API possua endpoints próprios e siga a arquitetura definida para o projeto.

A geração de JWT será implementada posteriormente.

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

# 11. Roadmap Técnico

## Sprint 1 ✅ Concluída

- Estrutura da Solution
- Configuração do Entity Framework Core
- Configuração do ASP.NET Core Identity
- Migration inicial do Identity
- Modelagem das entidades:
  - Person
  - Member
  - Instrument
  - Naipe
- Configuração das entidades
- Migration do domínio
- Atualização do banco de dados

## Sprint 2 (Em andamento)

Objetivos previstos:

- Casos de uso de cadastro de pessoas
- Casos de uso de cadastro de membros
- Endpoints REST
- DTOs
- Validações
- JWT
- Primeiros testes automatizados

---

# Histórico de Versões

| Versão | Data | Alterações |
|--------|------|------------|
| 0.1 | Agosto/2026 | Criação inicial do documento de arquitetura técnica. |