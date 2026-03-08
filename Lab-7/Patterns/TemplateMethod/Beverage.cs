namespace Lab7.Patterns.TemplateMethod;

public abstract class Beverage
{
    // Шаблонный метод — sealed, чтобы подклассы не нарушили порядок шагов
    public void PrepareRecipe()
    {
        BoilWater();
        Brew();
        PourInCup();

        if (CustomerWantsCondiments())
            AddCondiments();
    }

    private void BoilWater() => Console.WriteLine("  → Кипятим воду...");
    private void PourInCup() => Console.WriteLine("  → Наливаем в чашку...");

    protected abstract void Brew();

    protected abstract void AddCondiments();

 
    protected virtual bool CustomerWantsCondiments() => true;
}
