using System;

namespace Task5_OOP
{
    // Интерфейс пункта меню
    public interface ITask
    {
        string Title
        {
            get;
        }

        void Run();
    }
}
