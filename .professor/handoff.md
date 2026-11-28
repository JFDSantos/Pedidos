# Handoff 2026-11-28
Objetivo da sessão: Fase 0 (ambiente).
Feito: Docker 29.9.3 instalado (Windows). Container "rabbit" rodando com rabbitmq:4-management. Painel abre em localhost:15672 (guest/guest).
Falta: Fase 1 (producer, consumer, ack manual, prefetch). Usuário ainda não escreveu código.
Decisões e motivos: aprender do zero; estilo caveman por CLAUDE.md; memória no repo; 1h/semana.
Falhou, não repetir: nenhum.
Arquivos-chave: .professor/progresso.md, CLAUDE.md
Rodar/testar: docker ps (container "rabbit" deve aparecer); painel em http://localhost:15672
Próxima ação: primeira mensagem pelo painel: criar fila "teste", publicar mensagem, dar Get messages. Explicar conceito antes.
