namespace Lab7.Patterns.Mediator;

// Участник чата. Не знает о других участниках напрямую —
// всё взаимодействие происходит через <see cref="IMediator"/>.
public class User
{
    public string Name { get; }
    private readonly IMediator _mediator;

    public User(string name, IMediator mediator)
    {
        Name = name;
        _mediator = mediator;
    }

    //Отправить публичное сообщение всем участникам чата
    public void Send(string message)
        => _mediator.Broadcast(message, this);

    ///Отправить личное сообщение конкретному участнику
    public void SendPrivate(string message, string recipientName)
        => _mediator.SendPrivate(message, this, recipientName);

    //Покинуть чат
    public void Leave()
        => _mediator.Remove(this);

    // Методы получения сообщений (вызываются посредником) 

    public void OnReceive(string message, string senderName)
        => Console.WriteLine($"  [{Name}] получил от {senderName}: {message}");

    public void OnReceivePrivate(string message, string senderName)
        => Console.WriteLine($"  [{Name}] (личное) от {senderName}: {message}");

    public void OnSystemNotification(string notification)
        => Console.WriteLine($"  [{Name}] {notification}");
}
