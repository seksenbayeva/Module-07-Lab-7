namespace Lab7.Patterns.Command.Receivers;

/// Receiver: управляет охранной сигнализацией (расширение функционала)
public class Alarm
{
    public void Activate()   => Console.WriteLine("[Сигнализация] Активирована.");
    public void Deactivate() => Console.WriteLine("[Сигнализация] Снята с охраны.");
}
