using Lab7.Patterns.Command.Receivers;

namespace Lab7.Patterns.Command.Commands;

// Телевизор 
public class TvOnCommand : ICommand
{
    private readonly Television _tv;
    public TvOnCommand(Television tv) => _tv = tv;

    public void Execute() => _tv.TurnOn();
    public void Undo()    => _tv.TurnOff();
}

public class TvOffCommand : ICommand
{
    private readonly Television _tv;
    public TvOffCommand(Television tv) => _tv = tv;

    public void Execute() => _tv.TurnOff();
    public void Undo()    => _tv.TurnOn();
}

// Сигнализация 
public class AlarmActivateCommand : ICommand
{
    private readonly Alarm _alarm;
    public AlarmActivateCommand(Alarm alarm) => _alarm = alarm;

    public void Execute() => _alarm.Activate();
    public void Undo()    => _alarm.Deactivate();
}

public class AlarmDeactivateCommand : ICommand
{
    private readonly Alarm _alarm;
    public AlarmDeactivateCommand(Alarm alarm) => _alarm = alarm;

    public void Execute() => _alarm.Deactivate();
    public void Undo()    => _alarm.Activate();
}
