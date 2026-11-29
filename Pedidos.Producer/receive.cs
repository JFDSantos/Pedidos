using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

public static class Receive
{
    public static async Task ReceiveAsync(string hostName = "localhost")
    {
        var factory = new ConnectionFactory { HostName = hostName };
        await using var connection = await factory.CreateConnectionAsync();
        await using var channel = await connection.CreateChannelAsync();

        //Cria a fila caso não exista
        await channel.QueueDeclareAsync(queue: "pedidos", durable: true, exclusive: false, autoDelete: false,
            arguments: null);

        Console.WriteLine(" [*] Waiting for messages.");

        //Cria um consumidor assíncrono para receber mensagens da fila
        var consumer = new AsyncEventingBasicConsumer(channel);

        //cada mensagem chega como bytes. Converte pra texto e imprime.
        consumer.ReceivedAsync += (model, ea) =>
        {
            var body = ea.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);
            Console.WriteLine($" [x] Received {message}");
            return Task.CompletedTask;
        };

        //começa a receber da fila.
        //autoAck: true = o RabbitMQ considera entregue no momento em que manda.
        //Se o programa cair depois disso, a mensagem está perdida.
        await channel.BasicConsumeAsync("pedidos", autoAck: true, consumer: consumer);

        Console.WriteLine(" Press [enter] to exit.");
        Console.ReadLine();
    }
}