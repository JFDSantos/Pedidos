# Plano: Mensageria com RabbitMQ (Fase 1)

Modo: challenge. Você escreve todo o código. Eu escrevo os níveis e os done checks. Só ajudo quando você pedir.

Objetivo de aprendizado: entender fila, producer, consumer, ack manual e prefetch no RabbitMQ, usando C# com RabbitMQ.Client.

Playground: painel em http://localhost:15672 (guest/guest) e `docker exec rabbit rabbitmqctl`.

## Fim da fase (finish line)

1. Publicar 100 mensagens. Painel mostra 100 em `pedidos`.
2. Consumer processa as 100. `docker exec rabbit rabbitmqctl list_queues name messages_ready messages_unacknowledged` mostra `pedidos 0 0`.
3. Consumer para no meio, sem ack. A mensagem volta: `messages_ready` sobe para 1.
4. Dois consumers com prefetch 1. Nenhum tem mais de 1 mensagem não confirmada.

## Níveis

### Nível 0: Ambiente
Build: projeto console .NET com o pacote RabbitMQ.Client. Conecta em localhost, usuário guest.
Done check: `dotnet build` sem erro. `docker ps` mostra `rabbit` em execução.

### Nível 1: Producer
Build: publicar 1 mensagem de texto na fila `pedidos`. Fila durable. Usar o exchange padrão (routing key = nome da fila).
Done check: `docker exec rabbit rabbitmqctl list_queues name messages_ready` mostra `pedidos 1`.

### Nível 2: Consumer com ack manual
Build: consumir mensagens. Confirmar (ack) só depois de processar. Imprimir cada mensagem.
Done check: publicar 3. Consumer imprime 3 linhas. `list_queues name messages_ready messages_unacknowledged` mostra `pedidos 0 0`.

### Nível 3: Redelivery
Build: consumer recebe uma mensagem, não confirma, e encerra (Ctrl+C). A mensagem deve voltar para a fila.
Done check: publicar 1. Consumer recebe, não confirma, encerra. `list_queues` mostra `pedidos 1 0`.

### Nível 4: Prefetch
Build: limitar a 1 o número de mensagens não confirmadas por consumer. Simular 1 segundo de processamento por mensagem.
Done check: 2 consumers rodando. Publicar 10. `docker exec rabbit rabbitmqctl list_consumers queue_name prefetch_count` mostra 2 linhas com `pedidos 1`. Cada consumer imprime suas mensagens e recebe parte das 10.

## Fora desta fase (opcional)

Routing (direct, fanout, topic), saga, DLQ, idempotência, Outbox, MassTransit, EF Core, Testcontainers, OpenTelemetry, deploy. Não entram no fim da Fase 1.

## Regras
- Dúvida de conceito: eu explico antes de pedir código.
- Pedido de dica: escada de 1 a 5. Código só no nível 5.
- Testes: eu escrevo um teste de exemplo por nível. Você escreve testes só se pedir.
