namespace Lab7.Patterns.Command.Receivers;

/// Receiver: управляет дверью
public class Door
{
    private readonly string _location;

    public Door(string location) => _location = location;

    public void Open()  => Console.WriteLine($"[Дверь] {_location} — открыта.");
    public void Close() => Console.WriteLine($"[Дверь] {_location} — закрыта.");
}
