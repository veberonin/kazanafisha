using System;

namespace Task5_OOP
{
    // Класс пункта меню [1] Hello World!
    public class HelloWorldTask : MenuTask
    {
        public HelloWorldTask() : base("Hello World!")
        {
        }

        protected override void Execute()
        {
            ConsoleHelper.PrintLine("Hello world!");
        }
    }
}
