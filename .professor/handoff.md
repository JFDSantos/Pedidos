# Handoff 2026-11-29
Objetivo da sessão: retomar Fase 1 em sessão local (Windows, D:\Projetos\Pedidos).
Feito: Fase 0 ok. Modo challenge escolhido. PLAN.md aprovado e no repo (branch claude/exciting-ptolemy-ghol3f). Nível 0: `dotnet build` do Pedidos.Producer passou (net10.0). Falta confirmar `docker ps` com `rabbit` e `dotnet list package` com RabbitMQ.Client.
Falta: nível 0 (done check completo), níveis 1 a 4 de PLAN.md.
Decisões e motivos: challenge mode (usuário escreve todo o código; eu escrevo níveis e done checks); RabbitMQ.Client puro na fase 1; caveman por CLAUDE.md; 1h/semana.
Falhou, não repetir: nenhum.
Arquivos-chave: PLAN.md, .professor/progresso.md, .professor/licoes.md, CLAUDE.md
Rodar/testar: docker ps (container "rabbit"); dotnet list package (RabbitMQ.Client); painel em http://localhost:15672 (guest/guest)
Próxima ação: pedir ao usuário saída de `docker ps` e `dotnet list package`. Depois, nível 1 (producer publica em `pedidos`).
