using System;

namespace ApplicationConfiguration
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Тест 1: Логирование ВКЛ, Отладка ВЫКЛ");
            AppConfig.EnableLogging = true;
            AppConfig.DebugMode = false;

            Calculator.Add(5, 3);
            Calculator.Divide(10, 2);

            Console.WriteLine("Тест 2: Логирование ВКЛ, Отладка ВКЛ");
            AppConfig.EnableLogging = true;
            AppConfig.DebugMode = true;

            Calculator.Add(5, 3);
            Calculator.Divide(10, 2);

            Console.WriteLine("Тест 3: Логирование ВЫКЛ, Отладка ВЫКЛ");
            AppConfig.EnableLogging = false;
            AppConfig.DebugMode = false;

            double result = Calculator.Add(5, 3);
            Console.WriteLine($"Итоговый результат: {result}");

            Console.WriteLine("Тест 4: Деление на ноль");
            AppConfig.EnableLogging = true;

            Calculator.Divide(10, 0);
            Console.WriteLine($"Результат деления на ноль: {result}");
        }
    }
}
}