# Handoff 2026-11-28
Objetivo da sessão: montar o plano e criar a memória de estudo.
Feito: plano em 6 fases; .professor/ criado no repo com progresso e lições.
Falta: Fase 0 (ambiente e RabbitMQ no ar).
Decisões e motivos: aprender (sem foco em vaga), nível básico, 1h/semana, memória no repo. Projeto: loja com Orders.Api, Stock.Worker, Payment.Worker, Notification.Worker e Contracts.
Falhou, não repetir: nenhum ainda. O ambiente de nuvem não tem dotnet nem Docker; o usuário roda na máquina dele.
Arquivos-chave: .professor/progresso.md
Rodar/testar: docker compose up -d (após a Fase 0 criar o docker-compose.yml)
Próxima ação: instalar o SDK .NET LTS e o Docker, e confirmar que o painel do RabbitMQ abre em localhost:15672.
