namespace Lab7.Patterns.TemplateMethod;

public class Coffee : Beverage
{
    private readonly bool? _wantsCondiments;

    public Coffee(bool? wantsCondiments = null)
        => _wantsCondiments = wantsCondiments;

    protected override void Brew()
        => Console.WriteLine("  → Завариваем кофе через фильтр...");

    protected override void AddCondiments()
        => Console.WriteLine("  → Добавляем сахар и молоко...");

    protected override bool CustomerWantsCondiments()
    {
        if (_wantsCondiments.HasValue)
        {
            Console.WriteLine(_wantsCondiments.Value
                ? "  [Кофе] Добавки включены по настройке."
                : "  [Кофе] Добавки отключены по настройке.");
            return _wantsCondiments.Value;
        }

        // Интерактивный режим
        while (true)
        {
            Console.Write("  Хотите добавки к кофе? (да / нет): ");
            string? input = Console.ReadLine()?.Trim().ToLowerInvariant();

            if (input is "да" or "yes" or "y" or "д")
                return true;

            if (input is "нет" or "no" or "n" or "н")
                return false;

            Console.WriteLine("  [Кофе] Некорректный ввод. Введите «да» или «нет».");
        }
    }
}
