namespace Lab7.Patterns.TemplateMethod;

public class HotChocolate : Beverage
{
    protected override void Brew()
        => Console.WriteLine("  → Растворяем какао-порошок в горячей воде...");

    protected override void AddCondiments()
        => Console.WriteLine("  → Добавляем взбитые сливки и зефир...");
}
