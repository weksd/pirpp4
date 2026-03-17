using System;

namespace SmartCounter
{
    /// <summary>
    /// Класс, представляющий посетителя магазина
    /// </summary>
    public class Visitor
    {
        // Поля класса
        public string name; // Имя посетителя (публичное поле)

        // Статическое поле - общее для всех объектов
        // Оно хранит количество созданных посетителей
        public static int totalVisitors = 0;

        // Статическое поле для хранения всех имен (для истории)
        private static string allVisitors = "";

        /// <summary>
        /// Конструктор по умолчанию (без параметров)
        /// </summary>
        public Visitor()
        {
            name = "Неизвестный";
            totalVisitors++; // Увеличиваем счетчик при создании объекта
            allVisitors += $"• {name}\n";
        }

        /// <summary>
        /// Конструктор с параметром - принимает имя посетителя
        /// </summary>
        /// <param name="visitorName">Имя посетителя</param>
        public Visitor(string visitorName)
        {
            name = visitorName;
            totalVisitors++; // Увеличиваем счетчик при создании объекта
            allVisitors += $"• {name}\n";
        }

        /// <summary>
        /// Метод для вывода информации о конкретном посетителе
        /// </summary>
        public void PrintInfo()
        {
            string info = $"?? Посетитель: {name}";
            Console.WriteLine(info);
        }

        /// <summary>
        /// Переопределенный метод ToString для удобного отображения
        /// </summary>
        public override string ToString()
        {
            return $"?? {name}";
        }

        /// <summary>
        /// СТАТИЧЕСКИЙ МЕТОД - выводит общее количество посетителей
        /// Этот метод принадлежит классу, а не объекту
        /// </summary>
        public static void ShowTotalVisitors()
        {
            string message = $"?? Всего посетителей: {totalVisitors}";
            Console.WriteLine(message);
            Console.WriteLine($"\n?? Список всех посетителей:\n{allVisitors}");
        }

        /// <summary>
        /// Статический метод для получения общего количества посетителей
        /// </summary>
        public static int GetTotalVisitors()
        {
            return totalVisitors;
        }

        /// <summary>
        /// Статический метод для получения списка всех посетителей
        /// </summary>
        public static string GetAllVisitorsList()
        {
            return allVisitors;
        }

        /// <summary>
        /// Статический метод для сброса счетчика (для тестов)
        /// </summary>
        public static void ResetCounter()
        {
            totalVisitors = 0;
            allVisitors = "";
        }
    }
}