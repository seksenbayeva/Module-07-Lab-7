namespace Lab7.Patterns.Command;

// Общий интерфейс для всех команд умного дома
public interface ICommand
{
    void Execute();
    void Undo();
}
