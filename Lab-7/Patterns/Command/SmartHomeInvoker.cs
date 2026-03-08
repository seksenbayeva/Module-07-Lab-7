namespace Lab7.Patterns.Command;

// Invoker — вызывает команды и управляет историей для отмены.
// Поддерживает отмену произвольного количества последних команд.

public class SmartHomeInvoker
{
    private readonly Stack<ICommand> _history = new();

    //Выполнить команду и сохранить её в истории
    public void Execute(ICommand command)
    {
        command.Execute();
        _history.Push(command);
    }

    //Отменить последнюю команду
    public void UndoLast()
    {
        if (_history.Count == 0)
        {
            Console.WriteLine("[Invoker] История пуста — нечего отменять.");
            return;
        }

        _history.Pop().Undo();
        Console.WriteLine("[Invoker] Команда отменена.");
    }

    //Отменить указанное количество последних команд
    public void UndoLast(int count)
    {
        if (_history.Count == 0)
        {
            Console.WriteLine("[Invoker] История пуста — нечего отменять.");
            return;
        }

        int toUndo = Math.Min(count, _history.Count);
        Console.WriteLine($"[Invoker] Отменяем {toUndo} команд(у/ы)...");

        for (int i = 0; i < toUndo; i++)
            _history.Pop().Undo();
    }
}
