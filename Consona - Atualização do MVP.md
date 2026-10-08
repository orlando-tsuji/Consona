# Consona Atualização do planejamento do MVP

Data: 30/09/2026.

Este adendo atualiza a seção 9, Ordem sugerida de implementação, do documento Consona - Documento do MVP.docx. O arquivo Word permanece inalterado; este é o registro da revisão acordada até sua incorporação ao documento principal.

## Ordem revisada

| Sprint | Entrega |
|---|---|
| 1 | Base do backend, banco de dados, modelagem e infraestrutura do Identity |
| 2 | Cadastro e consulta de pessoas, instrumentos, naipes e membros |
| 3 | Autenticação e autorização: login, JWT, recuperação de senha, perfis de acesso, bloqueio de usuários inativos e testes de acesso |
| 4 | Eventos, convocações, respostas dos músicos e painel de confirmações |
| 5 | Obras, compositores, movimentos e repertórios |
| 6 | Partituras, partes por instrumento, versionamento e download protegido |
| 7 | Presença, notificações, auditoria e ajustes finais |

A configuração do Identity já existente é infraestrutura da Sprint 1. A funcionalidade completa de acesso fica na Sprint 3, depois de Members. O frontend React + Vite permanece pendente e deverá acompanhar as entregas; nenhuma tela é considerada concluída apenas pela existência de endpoints.

## Estado da Sprint 2

Persons, Instruments e Naipes possuem endpoints de cadastro, listagem e busca por ID no código. O fluxo de Naipes foi revisado estaticamente; cenários HTTP e ajustes registrados na arquitetura ainda precisam ser verificados. A Sprint 2 continua aberta.

Próximo passo: CreateMember, seguido de consultas de membros, incluindo membros ativos (US-008). Antes da implementação, definir a regra de vínculos por pessoa. O banco atual permite múltiplos Members para a mesma Person.

## Ajuste do modelo inicial

Para o MVP atual, cada Member referencia um Instrument e um Naipe. A associação de múltiplos instrumentos por vínculo do diagrama inicial não faz parte desta implementação; não será criada MemberInstrument nesta etapa. A US-006 deve ser interpretada conforme esse recorte.

## Distribuição do produto

Consona será um produto de código fechado, com repositório privado e sem licença de código aberto por enquanto.
