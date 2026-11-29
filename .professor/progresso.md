# Progresso
Objetivo: aprender mensageria (RabbitMQ) e arquitetura orientada a eventos com .NET
Nível: iniciante em mensageria, nunca abriu RabbitMQ antes; básico em C#/.NET | Horas/semana: 1
Atualizado: 2026-11-29

## Trilha
- [x] Fase 0: Fundação (Docker, RabbitMQ no ar, painel aberto) | feito | projeto: Pedidos | 2026-11-28
- [ ] Fase 1: Mensageria básica (producer, consumer, ack manual, prefetch) | em andamento (modo challenge, PLAN.md; nível 0 com build ok) | projeto: Pedidos
- [ ] Fase 2: Roteamento (direct, fanout, topic) | pendente | projeto: Pedidos
- [ ] Fase 3: Saga coreografada (estoque, pagamento, compensação) | pendente | projeto: Pedidos
- [ ] Fase 4: Resiliência (retry, DLQ, idempotência, Outbox) | pendente | projeto: Pedidos
- [ ] Fase 5: Qualidade (EF Core, Testcontainers, OpenTelemetry) | pendente | projeto: Pedidos
- [ ] Fase 6: Portfólio (README, CI, deploy) | pendente | projeto: Pedidos

## Projetos
- Pedidos | em planejamento | repo: jfdsantos/pedidos (branch claude/gifted-faraday-lgc3le) | deploy: - | handoff: ver handoff.md

## Próximo passo
Nível 0 validado (2026-11-29): build ok, RabbitMQ.Client 7.2.2, container `rabbit` up.
CS8802 corrigido (2026-11-29): único top-level entrypoint em `Program.cs`; publisher em `Send.SendAsync()`; consumer em `Receive.ReceiveAsync()`.
Nível 1 validado (2026-11-29): `list_queues` mostra `pedidos 1`. Ajustes feitos e validados (build ok): conexão não usada removida de `Program.cs`; `Persistent = true` em `send.cs`. Próximo: nível 2, consumer com ack manual.

## Ponteiros
- Lições e dúvidas: .professor/licoes.md
- Retomar sessão: .professor/handoff.md
- Decisões de stack (com data): 2026-11-28 usar RabbitMQ.Client puro na fase 1 e MassTransit depois; SQLite até a fase 5, depois Postgres
- Ritmo: 1h/semana. Fases longas: marque o que é mínimo para a fase valer e o que é extra.
