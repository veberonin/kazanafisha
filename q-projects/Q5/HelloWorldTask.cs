namespace Q5
{
    // ПУНКТ МЕНЮ [1]: Hello World. Минимальный пример
    // наследника Task: base(1, "Hello World!") = номер и заголовок
    internal sealed class HelloWorldTask : Task
    {
        public HelloWorldTask() : base(1, "Hello World!")
        {
        }

        public void Execute()
        {
            ConsoleIO.WriteLine("\nHello World!\n");
        }
    }
}
