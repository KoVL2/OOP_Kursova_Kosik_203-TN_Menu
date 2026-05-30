using Kursova_Kosik.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//Модель даних (властивості страви)
namespace Kursova_Kosik.Models
{
    // Клас, що представляє одну страву в меню
    public class MenuItem
    {
        // Поля (властивості)
        public string Name { get; set; }      // Назва страви
        public string Category { get; set; }  // Категорія (Перші страви, Другі страви, Десерти, Напої)
        public decimal Price { get; set; }    // Ціна (грн)
        public string Unit { get; set; }      // Одиниця виміру (300 мл, 150 г, 1 шт.)

        // Конструктор без параметрів (для серіалізації)
        public MenuItem() { }

        // Конструктор з параметрами (для створення нової страви)
        public MenuItem(string name, string category, decimal price, string unit)
        {
            Name = name;
            Category = category;
            Price = price;
            Unit = unit;
        }

        // Конструктор копіювання (для створення копії об'єкта)
        public MenuItem(MenuItem other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));

            Name = other.Name;
            Category = other.Category;
            Price = other.Price;
            Unit = other.Unit;
        }

        // Перевизначений метод ToString() для зручного виведення
        public override string ToString()
        {
            return $"{Name} ({Category}) - {Price} {Unit}";
        }

        // Перевірка, чи є страва коректною (валідація)
        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(Name) &&
                   !string.IsNullOrWhiteSpace(Category) &&
                   Price > 0 &&
                   !string.IsNullOrWhiteSpace(Unit);
        }

        // Отримання форматованого рядка для збереження у файл
        public string ToFileString()
        {
            return $"{Name}|{Category}|{Price}|{Unit}";
        }

        // Створення об'єкта з рядка файлу
        public static MenuItem FromFileString(string line)
        {
            if (string.IsNullOrWhiteSpace(line))
                return null;

            string[] parts = line.Split('|');
            if (parts.Length == 4 && decimal.TryParse(parts[2], out decimal price))
            {
                return new MenuItem(parts[0], parts[1], price, parts[3]);
            }
            return null;
        }
        // Метод для валідації даних страви та викидання відповідних виключень
        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(Name))
                throw new InvalidNameException();
            if (Price <= 0)
                throw new InvalidPriceException();
            if (string.IsNullOrWhiteSpace(Category))
                throw new InvalidCategoryException();
            if (string.IsNullOrWhiteSpace(Unit))
                throw new InvalidUnitException();
        }
    }
}