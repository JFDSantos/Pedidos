using RabbitMQ.Client;
using System.Text;

//Argumento que vem depois do run
var mode = args.Length > 0 ? args[0].ToLowerInvariant() : "send"; 

if (mode == "receive")
{
    await Receive.ReceiveAsync();
}
else
{
    await Send.SendAsync();
}