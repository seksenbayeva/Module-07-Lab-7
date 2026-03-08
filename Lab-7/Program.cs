using Lab7.Patterns.Command;
using Lab7.Patterns.Command.Commands;
using Lab7.Patterns.Command.Receivers;
using Lab7.Patterns.Mediator;
using Lab7.Patterns.TemplateMethod;

namespace Lab7;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        CommandDemo();
        TemplateMethodDemo();
        MediatorDemo();
    }

    //  ПАТТЕРН 1: КОМАНДА
    static void CommandDemo()
    {
        PrintHeader("ПАТТЕРН «КОМАНДА» — Система управления умным домом");

        var invoker = new SmartHomeInvoker();
        var light = new Light("Гостиная");
        var door = new Door("Входная дверь");
        var thermostat = new Thermostat();
        var tv = new Television("Спальня");
        var alarm = new Alarm();

        Console.WriteLine("\n--- Выполнение команд ---");
        invoker.Execute(new LightOnCommand(light));
        invoker.Execute(new DoorOpenCommand(door));
        invoker.Execute(new TemperatureIncreaseCommand(thermostat, 3));
        invoker.Execute(new TvOnCommand(tv));
        invoker.Execute(new AlarmActivateCommand(alarm));
        invoker.Execute(new DoorCloseCommand(door));
        invoker.Execute(new LightOffCommand(light));

        Console.WriteLine("\n--- Отмена последней команды ---");
        invoker.UndoLast();

        Console.WriteLine("\n--- Отмена последних 3 команд ---");
        invoker.UndoLast(3);

        Console.WriteLine("\n--- Отмена при пустой истории ---");
        invoker.UndoLast(100);
        invoker.UndoLast(); // история пуста — обработка ошибки
    }

    //  ПАТТЕРН 2: ШАБЛОННЫЙ МЕТОД
    static void TemplateMethodDemo()
    {
        PrintHeader("ПАТТЕРН «ШАБЛОННЫЙ МЕТОД» — Приготовление напитков");

        Console.WriteLine("\n=== Чай ===");
        new Tea().PrepareRecipe();

        Console.WriteLine("\n=== Горячий шоколад ===");
        new HotChocolate().PrepareRecipe();

        Console.WriteLine("\n=== Кофе (добавки отключены) ===");
        new Coffee(wantsCondiments: false).PrepareRecipe();

        Console.WriteLine("\n=== Кофе (добавки включены) ===");
        new Coffee(wantsCondiments: true).PrepareRecipe();
    }

    //  ПАТТЕРН 3: ПОСРЕДНИК
    static void MediatorDemo()
    {
        PrintHeader("ПАТТЕРН «ПОСРЕДНИК» — Чат-комната");

        var chat = new ChatRoom("Общий чат");

        Console.WriteLine("\n--- Участники входят ---");
        var alice = new User("Анна", chat);
        var bob = new User("Максим", chat);
        var carol = new User("Дима", chat);

        chat.Register(alice);
        chat.Register(bob);
        chat.Register(carol);

        Console.WriteLine("\n--- Публичные сообщения ---");
        alice.Send("Привет всем!");
        bob.Send("Привет, Анна!");

        Console.WriteLine("\n--- Личное сообщение ---");
        carol.SendPrivate("Анна, есть минута?", "Анна");

        Console.WriteLine("\n--- Ошибка: личное сообщение несуществующему пользователю ---");
        bob.SendPrivate("Привет, Катя!", "Катя");

        Console.WriteLine("\n--- Максим покидает чат ---");
        bob.Leave();

        Console.WriteLine("\n--- Ошибка: сообщение после выхода из чата ---");
        bob.Send("Я ещё здесь?");

        Console.WriteLine("\n--- Анна пишет оставшимся ---");
        alice.Send("Нас осталось двое.");
    }

    static void PrintHeader(string title)
    {
        Console.WriteLine();
        Console.WriteLine(new string('═', 62));
        Console.WriteLine($"  {title}");
        Console.WriteLine(new string('═', 62));
    }
}

