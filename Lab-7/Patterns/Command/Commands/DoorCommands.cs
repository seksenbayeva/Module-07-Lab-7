using Lab7.Patterns.Command.Receivers;

namespace Lab7.Patterns.Command.Commands;

public class DoorOpenCommand : ICommand
{
    private readonly Door _door;
    public DoorOpenCommand(Door door) => _door = door;

    public void Execute() => _door.Open();
    public void Undo()    => _door.Close();
}

public class DoorCloseCommand : ICommand
{
    private readonly Door _door;
    public DoorCloseCommand(Door door) => _door = door;

    public void Execute() => _door.Close();
    public void Undo()    => _door.Open();
}
