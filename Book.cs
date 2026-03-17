using System;

namespace BookShelf
{
    /// <summary>
    /// Класс, представляющий книгу в библиотеке
    /// </summary>
    public class Book
    {
        // Поля класса с модификатором public и значениями по умолчанию
        public string title = "Неизвестно";
        public string author = "Неизвестен";
        public int year;

        /// <summary>
        /// Метод для вывода информации о книге
        /// </summary>
        public void GetInfo()
        {
            // Форматируем вывод в соответствии с заданием: «Анна Каренина», Лев Толстой (1877)
            string info = $"«{title}», {author} ({year})";

            // Выводим в консоль (для соответствия заданию)
            Console.WriteLine(info);
        }

        /// <summary>
        /// Переопределенный метод ToString для удобного отображения
        /// </summary>
        public override string ToString()
        {
            return $"«{title}», {author} ({year})";
        }
    }
}