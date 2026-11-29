using RabbitMQ.Client;
using System.Text;

public static class Send
{
    public static async Task SendAsync(string hostName = "localhost")
    {
        var factory = new ConnectionFactory { HostName = hostName }; 
        await using var connection = await factory.CreateConnectionAsync();
        await using var channel = await connection.CreateChannelAsync();

        var properties = new BasicProperties();

        //Define que a mensagem será persistente, ou seja, não será perdida caso o RabbitMQ seja reiniciado
        properties.Persistent = true;

        //Cria a fila caso não exista
        await channel.QueueDeclareAsync(queue: "pedidos", durable: true, exclusive: false, autoDelete: false,
            arguments: null);

        //Cria a mensagem que será enviada para a fila e encoda em bytes
        const string message = "Pedido 1";
        var body = Encoding.UTF8.GetBytes(message);

        //Publica a mensagem na fila
        await channel.BasicPublishAsync(
            exchange: string.Empty, 
            routingKey: "pedidos", 
            body: body, 
            mandatory: true, 
            basicProperties: properties);

        Console.WriteLine($" [x] Sent {message}");
    }
}