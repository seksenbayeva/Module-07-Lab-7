namespace Lab7.Patterns.Command.Receivers;

// Receiver: управляет температурой через термостат
public class Thermostat
{
    public int Temperature { get; private set; } = 20;

    public void Increase(int delta)
    {
        Temperature += delta;
        Console.WriteLine($"[Термостат] Температура повышена до {Temperature}°C.");
    }

    public void Decrease(int delta)
    {
        Temperature -= delta;
        Console.WriteLine($"[Термостат] Температура снижена до {Temperature}°C.");
    }
}
