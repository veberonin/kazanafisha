namespace Q5
{
    // ПУНКТ МЕНЮ [0]: выход. Наследник Task — конструктор
    // через base задаёт номер и заголовок пункта.
    // В классе нет ни чтения, ни расчётов — только своя функция.
    internal sealed class ExitTask : Task
    {
        public ExitTask() : base(0, "Exit")
        {
        }

        // У Exit нет параметров: печатает прощание, а Menu
        // после вызова делает return и завершает программу
        public void Execute()
        {
            ConsoleIO.WriteLine("Program will be closed now. Bye");
        }
    }
}
