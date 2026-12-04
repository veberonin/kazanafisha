using System;

namespace Task5_OOP
{
    // Базовый абстрактный класс для всех пунктов меню.
    // Содержит общий функционал (заголовок и шаблон запуска) и не содержит чтения данных.
    public abstract class MenuTask : ITask
    {
        protected string strTitle;

        public MenuTask(string strTitle)
        {
            this.strTitle = strTitle;
        }

        public string Title
        {
            get
            {
                return strTitle;
            }
        }

        public virtual void Run()
        {
            ConsoleHelper.PrintEmptyLine();
            ConsoleHelper.PrintLine("=== " + strTitle + " ===");
            Execute();
            ConsoleHelper.PrintEmptyLine();
        }

        protected abstract void Execute();
    }
}
