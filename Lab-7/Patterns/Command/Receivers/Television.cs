namespace Lab7.Patterns.Command.Receivers;

/// Receiver: управляет телевизором (расширение функционала)
public class Television
{
    private readonly string _location;

    public Television(string location) => _location = location;

    public void TurnOn()  => Console.WriteLine($"[ТВ]    {_location} — включён.");
    public void TurnOff() => Console.WriteLine($"[ТВ]    {_location} — выключен.");
}
