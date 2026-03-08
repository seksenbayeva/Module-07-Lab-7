namespace Lab7.Patterns.TemplateMethod;

public class Tea : Beverage
{
    protected override void Brew()
        => Console.WriteLine("  → Завариваем чайный пакетик...");

    protected override void AddCondiments()
        => Console.WriteLine("  → Добавляем лимон...");

    // Hook не переопределяем: лимон добавляется всегда
}
