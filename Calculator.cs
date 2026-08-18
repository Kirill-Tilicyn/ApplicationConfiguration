using System;

namespace ApplicationConfiguration
{
    public class Calculator
    {
        public static double Add(double firstNumber, double secondNumber)
        {
            if (AppConfig.EnableLogging)
            {
                Console.WriteLine($"[LOG] Вызван Add c параметрами: {firstNumber}, {secondNumber}");
            }

            if (AppConfig.DebugMode)
            {
                Console.WriteLine($"[DEBUG] Начинается сложение чисел: {firstNumber}, {secondNumber}");
            }

            double result = firstNumber + secondNumber;

            if (AppConfig.EnableLogging)
            {
                Console.WriteLine($"[LOG] Результат Add: {result}");
            }

            return result;
        }

        public static double Subtract(double firstNumber, double secondNumber)
        {

            if (AppConfig.EnableLogging)
            {
                Console.WriteLine($"[LOG] Вызван Subtract c параметрами: {firstNumber}, {secondNumber}");
            }

            if (AppConfig.DebugMode)
            {
                Console.WriteLine($"[DEBUG] Начинается вычитание: {secondNumber} из {firstNumber}");
            }

            double result = firstNumber - secondNumber;

            if (AppConfig.EnableLogging)
            {
                Console.WriteLine($"[LOG] Результат Subtract: {result}");
            }

            return result;
        }

        public static double Multiply(double firstNumber, double secondNumber)
        {
            if (AppConfig.EnableLogging)
            {
                Console.WriteLine($"[LOG] Вызван Multiply c параметрами: {firstNumber}, {secondNumber}");
            }

            if (AppConfig.DebugMode)
            {
                Console.WriteLine($"[DEBUG] Начинается умножение чисел : {firstNumber}, {secondNumber}");
            }

            double result = firstNumber * secondNumber;

            if (AppConfig.EnableLogging)
            {
                Console.WriteLine($"[LOG] Результат Multiply: {result}");
            }

            return result;
        }

        public static double Divide(double firstNumber, double secondNumber)
        {
            if (AppConfig.EnableLogging)
            {
                Console.WriteLine($"[LOG] Вызван Divide с параметрами: {firstNumber}, {secondNumber}");
            }

            if (AppConfig.DebugMode)
            {
                Console.WriteLine($"[DEBUG] Проверяю, равен ли делитель нулю...");
            }

            if (secondNumber == 0)
            {
                if (AppConfig.EnableLogging)
                {
                    Console.WriteLine($"[ОШИБКА] Попытка деления на ноль! Возвращено: 0");
                }

                return 0;
            }

            double result = firstNumber / secondNumber;

            if (AppConfig.EnableLogging)
            {
                Console.WriteLine($"[LOG] Результат Divide: {result}");
            }

            return result;
        }
    }
}