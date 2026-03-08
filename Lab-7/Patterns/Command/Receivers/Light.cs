namespace Lab7.Patterns.Command.Receivers;

/// Receiver: управляет лампой в указанном помещении
public class Light
{
    private readonly string _location;

    public Light(string location) => _location = location;

    public void TurnOn()  => Console.WriteLine($"[Свет]  {_location} — включён.");
    public void TurnOff() => Console.WriteLine($"[Свет]  {_location} — выключен.");
}
