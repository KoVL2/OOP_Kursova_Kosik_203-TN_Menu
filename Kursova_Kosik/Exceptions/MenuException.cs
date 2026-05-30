using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//Власні класи винятків для обробки помилок валідації
namespace Kursova_Kosik.Exceptions
{
    // Власний клас винятку для помилок, пов'язаних з меню ресторану
    public class MenuException : Exception
    {
        // Конструктор за замовчуванням
        public MenuException() : base() { }

        // Конструктор з повідомленням про помилку
        // <param name="message">Текст повідомлення</param>
        public MenuException(string message) : base(message) { }

        // Конструктор з повідомленням та внутрішнім винятком
        public MenuException(string message, Exception inner) : base(message, inner) { }
    }

    // Виняток для помилок, пов'язаних з назвою страви
    public class InvalidNameException : MenuException
    {
        public InvalidNameException() : base("Назва страви не може бути порожньою!") { }
        public InvalidNameException(string message) : base(message) { }
    }

    // Виняток для помилок, пов'язаних з ціною страви
    public class InvalidPriceException : MenuException
    {
        public InvalidPriceException() : base("Ціна повинна бути більшою за нуль!") { }
        public InvalidPriceException(string message) : base(message) { }
    }

    // Виняток для помилок, пов'язаних з категорією страви
    public class InvalidCategoryException : MenuException
    {
        public InvalidCategoryException() : base("Невірна категорія страви!") { }
        public InvalidCategoryException(string message) : base(message) { }
    }

    // Виняток для помилок, пов'язаних з одиницею виміру
    public class InvalidUnitException : MenuException
    {
        public InvalidUnitException() : base("Одиниця виміру не може бути порожньою!") { }
        public InvalidUnitException(string message) : base(message) { }
    }

    // Виняток, коли страва не знайдена
    public class DishNotFoundException : MenuException
    {
        public DishNotFoundException() : base("Страву не знайдено!") { }
        public DishNotFoundException(string message) : base(message) { }
    }

    // Виняток для помилок збереження/завантаження файлу
    public class FileOperationException : MenuException
    {
        public FileOperationException() : base("Помилка роботи з файлом!") { }
        public FileOperationException(string message) : base(message) { }
        public FileOperationException(string message, Exception inner) : base(message, inner) { }
    }
}