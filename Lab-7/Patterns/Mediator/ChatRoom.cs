namespace Lab7.Patterns.Mediator;


// Конкретный посредник — чат-комната.
//Управляет участниками, маршрутизирует публичные и личные сообщения,
// рассылает системные уведомления о входе/выходе пользователей.

public class ChatRoom : IMediator
{
    private readonly string _name;
    private readonly List<User> _users = new();

    public ChatRoom(string name) => _name = name;

 
    public void Register(User user)
    {
        _users.Add(user);
        NotifyAll($"Пользователь «{user.Name}» присоединился к чату.");
    }


    public void Remove(User user)
    {
        if (!_users.Remove(user))
        {
            Console.WriteLine($"[Система] Ошибка: «{user.Name}» не является участником чата.");
            return;
        }

        NotifyAll($"Пользователь «{user.Name}» покинул чат.");
    }


    public void Broadcast(string message, User sender)
    {
        if (!_users.Contains(sender))
        {
            Console.WriteLine($"[Система] Ошибка: «{sender.Name}» не является участником и не может писать в чат.");
            return;
        }

        Console.WriteLine($"[{_name}] {sender.Name}: {message}");

        foreach (var user in _users.Where(u => u != sender))
            user.OnReceive(message, sender.Name);
    }


    public void SendPrivate(string message, User sender, string recipientName)
    {
        if (!_users.Contains(sender))
        {
            Console.WriteLine($"[Система] Ошибка: «{sender.Name}» не является участником чата.");
            return;
        }

        var recipient = _users.FirstOrDefault(u => u.Name == recipientName);
        if (recipient is null)
        {
            Console.WriteLine($"[Система] Ошибка: пользователь «{recipientName}» не найден в чате.");
            return;
        }

        Console.WriteLine($"[Личное] {sender.Name} → {recipientName}: {message}");
        recipient.OnReceivePrivate(message, sender.Name);
    }

    private void NotifyAll(string notification)
    {
        Console.WriteLine($"[Система] {notification}");
        foreach (var user in _users)
            user.OnSystemNotification(notification);
    }
}
