using Lab7.Patterns.Command.Receivers;

namespace Lab7.Patterns.Command.Commands;

public class TemperatureIncreaseCommand : ICommand
{
    private readonly Thermostat _thermostat;
    private readonly int _delta;

    public TemperatureIncreaseCommand(Thermostat thermostat, int delta)
    {
        _thermostat = thermostat;
        _delta = delta;
    }

    public void Execute() => _thermostat.Increase(_delta);
    public void Undo()    => _thermostat.Decrease(_delta);
}

public class TemperatureDecreaseCommand : ICommand
{
    private readonly Thermostat _thermostat;
    private readonly int _delta;

    public TemperatureDecreaseCommand(Thermostat thermostat, int delta)
    {
        _thermostat = thermostat;
        _delta = delta;
    }

    public void Execute() => _thermostat.Decrease(_delta);
    public void Undo()    => _thermostat.Increase(_delta);
}
