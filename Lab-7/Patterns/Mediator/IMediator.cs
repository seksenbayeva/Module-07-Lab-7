namespace Lab7.Patterns.Mediator;

// Интерфейс посредника — определяет контракт взаимодействия
// между участниками чата без прямых связей между ними.

public interface IMediator
{
    void Register(User user);
    void Remove(User user);
    void Broadcast(string message, User sender);
    void SendPrivate(string message, User sender, string recipientName);
}
