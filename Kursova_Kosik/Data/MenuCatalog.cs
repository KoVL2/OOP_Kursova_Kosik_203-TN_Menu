using Kursova_Kosik.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//Клас-менеджер, який працює з колекцією MenuItem (додавання, видалення, сортування, фільтрація)
namespace Kursova_Kosik.Data
{
    public class MenuCatalog
    {
        private List<MenuItem> items;   // список страв
        private string dataFile;        // шлях до файлу даних

        // Конструктор – отримує шлях до файлу
        public MenuCatalog(string filePath)
        {
            dataFile = filePath;
            items = new List<MenuItem>();
        }

        // Завантаження з файлу (якщо файл існує)
        public void Load()
        {
            if (!File.Exists(dataFile))
                return;

            items.Clear();
            string[] lines = File.ReadAllLines(dataFile);
            foreach (string line in lines)
            {
                string[] parts = line.Split('|');
                if (parts.Length == 4 && decimal.TryParse(parts[2], NumberStyles.Any, CultureInfo.InvariantCulture, out decimal price))
                {
                    items.Add(new MenuItem(parts[0], parts[1], price, parts[3]));
                }
            }
        }

        // Збереження у файл
        public void Save()
        {
            using (StreamWriter writer = new StreamWriter(dataFile))
            {
                foreach (MenuItem item in items)
                {
                    writer.WriteLine($"{item.Name}|{item.Category}|{item.Price.ToString(CultureInfo.InvariantCulture)}|{item.Unit}");
                }
            }
        }

        // Додати нову страву (з автоматичним збереженням)
        public void Add(MenuItem item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));
            if (string.IsNullOrWhiteSpace(item.Name))
                throw new InvalidOperationException("Назва не може бути порожньою");
            if (item.Price <= 0)
                throw new InvalidOperationException("Ціна повинна бути додатною");

            items.Add(item);
            Save();   // одразу зберігаємо зміни
        }

        // Видалити страву (за об'єктом)
        public void Remove(MenuItem item)
        {
            if (items.Contains(item))
                items.Remove(item);
            Save();
        }

        // Видалити за індексом
        public void RemoveAt(int index)
        {
            if (index >= 0 && index < items.Count)
                items.RemoveAt(index);
            Save();
        }

        // Отримати всі страви (копія списку)
        public List<MenuItem> GetAll()
        {
            return new List<MenuItem>(items);
        }

        // Фільтрація за категорією
        public List<MenuItem> GetByCategory(string category)
        {
            List<MenuItem> result = new List<MenuItem>();
            foreach (MenuItem item in items)
                if (item.Category == category)
                    result.Add(item);
            return result;
        }

        // Сортування

        // Сортування за назвою (за зростанням, А-Я)
        public List<MenuItem> SortByName()
        {
            List<MenuItem> sorted = new List<MenuItem>(items);
            for (int i = 0; i < sorted.Count - 1; i++)
                for (int j = 0; j < sorted.Count - i - 1; j++)
                    if (string.Compare(sorted[j].Name, sorted[j + 1].Name) > 0)
                    {
                        MenuItem temp = sorted[j];
                        sorted[j] = sorted[j + 1];
                        sorted[j + 1] = temp;
                    }
            return sorted;
        }

        // Сортування за назвою (за спаданням, Я-А)
        public List<MenuItem> SortByNameDescending()
        {
            List<MenuItem> sorted = new List<MenuItem>(items);
            for (int i = 0; i < sorted.Count - 1; i++)
                for (int j = 0; j < sorted.Count - i - 1; j++)
                    if (string.Compare(sorted[j].Name, sorted[j + 1].Name) < 0)
                    {
                        MenuItem temp = sorted[j];
                        sorted[j] = sorted[j + 1];
                        sorted[j + 1] = temp;
                    }
            return sorted;
        }

        // Сортування за ціною (за зростанням, від дешевих до дорогих)
        public List<MenuItem> SortByPrice()
        {
            List<MenuItem> sorted = new List<MenuItem>(items);
            for (int i = 0; i < sorted.Count - 1; i++)
                for (int j = 0; j < sorted.Count - i - 1; j++)
                    if (sorted[j].Price > sorted[j + 1].Price)
                    {
                        MenuItem temp = sorted[j];
                        sorted[j] = sorted[j + 1];
                        sorted[j + 1] = temp;
                    }
            return sorted;
        }

        // Сортування за ціною (за спаданням, від дорогих до дешевих)
        public List<MenuItem> SortByPriceDescending()
        {
            List<MenuItem> sorted = new List<MenuItem>(items);
            for (int i = 0; i < sorted.Count - 1; i++)
                for (int j = 0; j < sorted.Count - i - 1; j++)
                    if (sorted[j].Price < sorted[j + 1].Price)
                    {
                        MenuItem temp = sorted[j];
                        sorted[j] = sorted[j + 1];
                        sorted[j + 1] = temp;
                    }
            return sorted;
        }

        // Пошук

        // Пошук за частковою назвою (без урахування регістру)
        public List<MenuItem> SearchByName(string substring)
        {
            List<MenuItem> result = new List<MenuItem>();
            if (string.IsNullOrWhiteSpace(substring))
                return GetAll();

            foreach (MenuItem item in items)
                if (item.Name.ToLower().Contains(substring.ToLower()))
                    result.Add(item);
            return result;
        }
    }
}