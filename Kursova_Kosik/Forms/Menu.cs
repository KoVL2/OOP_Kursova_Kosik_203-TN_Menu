using Kursova_Kosik.Data;
using Kursova_Kosik.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using MenuItem = Kursova_Kosik.Models.MenuItem;
// Головна форма для відображення меню ресторану, фільтрації, сортування та управління стравами
namespace Kursova_Kosik
{
    public partial class Menu : Form
    {
        private MenuCatalog catalog;
        private string dataFile = "menu.txt";
        // Використовуємо конструктор для ініціалізації компонентів, налаштування DataGridView та завантаження даних
        public Menu()
        {
            InitializeComponent();
            SetupDataGridView();
            LoadData();
            cmbForCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbName.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPrice.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbForCategory.SelectedIndex = -1;
            cmbName.SelectedIndex = -1;
            cmbPrice.SelectedIndex = -1;

        }
        // Метод для завантаження даних з файлу та оновлення таблиці
        private void LoadData()
        {
            catalog = new MenuCatalog(dataFile);
            catalog.Load();

            RefreshDataGrid(catalog.GetAll());
        }
        // Налаштування стовпців та властивостей DataGridView для відображення меню
        private void SetupDataGridView()
        {
            dgvMenu.Columns.Clear();
            dgvMenu.Columns.Add("Name", "Назва");
            dgvMenu.Columns.Add("Category", "Категорія");
            dgvMenu.Columns.Add("Price", "Ціна (грн)");
            dgvMenu.Columns.Add("Unit", "Одиниця");
            dgvMenu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMenu.AllowUserToAddRows = false;
            dgvMenu.ReadOnly = true;
        }
        // Метод для оновлення даних у DataGridView на основі переданого списку страв
        private void RefreshDataGrid(System.Collections.Generic.List<MenuItem> items)
        {
            dgvMenu.Rows.Clear();
            foreach (var item in items)
            {
                dgvMenu.Rows.Add(item.Name, item.Category, item.Price, item.Unit);
            }
        }

        // Кнопки фільтрації за категоріями
        private void btnFirstdish_Click(object sender, EventArgs e)
        {
            RefreshDataGrid(catalog.GetByCategory("Перші страви"));
        }

        private void btnSeconddish_Click(object sender, EventArgs e)
        {
            RefreshDataGrid(catalog.GetByCategory("Другі страви"));
        }

        private void btnDessert_Click(object sender, EventArgs e)
        {
            RefreshDataGrid(catalog.GetByCategory("Десерти"));
        }

        private void btnDrinks_Click(object sender, EventArgs e)
        {
            RefreshDataGrid(catalog.GetByCategory("Напої"));
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            RefreshDataGrid(catalog.GetAll());
        }

        // Кнопка додавання страви (на формі) - отримує дані з окремих полів: назва, категорія, ціна, одиниця виміру
        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Отримуємо дані
            string name = txtForName.Text.Trim();
            string category = cmbForCategory.SelectedItem?.ToString();
            string priceText = txtForPrice.Text.Trim();
            string unit = txtForUnit.Text.Trim();

            // Валідація
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введіть назву страви!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtForName.Focus();
                return;
            }
            if (category == null)
            {
                MessageBox.Show("Виберіть категорію!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbForCategory.Focus();
                return;
            }
            if (!decimal.TryParse(priceText, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal price) || price <= 0)
            {
                MessageBox.Show("Введіть коректну ціну (більше 0)!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtForPrice.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(unit))
            {
                MessageBox.Show("Введіть одиницю виміру (наприклад, 200 мл, 150 г, 1 шт.)!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtForUnit.Focus();
                return;
            }

            // Додаємо страву
            MenuItem newItem = new MenuItem(name, category, price, unit);
            catalog.Add(newItem);
            RefreshDataGrid(catalog.GetAll());

            // Очищаємо поля
            txtForName.Clear();
            cmbForCategory.SelectedIndex = -1;
            txtForPrice.Clear();
            txtForUnit.Clear();

            MessageBox.Show($"Страву '{name}' додано!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        // Кнопка редагування вибраної страви (на формі) - відкриває вікно для зміни даних
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvMenu.CurrentRow != null)
            {
                string oldName = dgvMenu.CurrentRow.Cells["Name"].Value.ToString();
                var item = catalog.GetAll().Find(x => x.Name == oldName);
                if (item == null) return;
                // Вікно для редагування
                string newName = Microsoft.VisualBasic.Interaction.InputBox("Нова назва:", "Редагування", item.Name);
                if (!string.IsNullOrEmpty(newName)) item.Name = newName;
                string newCategory = Microsoft.VisualBasic.Interaction.InputBox("Нова категорія:", "Редагування", item.Category);
                if (!string.IsNullOrEmpty(newCategory)) item.Category = newCategory;
                if (decimal.TryParse(Microsoft.VisualBasic.Interaction.InputBox("Нова ціна:", "Редагування", item.Price.ToString()), out decimal newPrice))
                    item.Price = newPrice;
                string newUnit = Microsoft.VisualBasic.Interaction.InputBox("Нова одиниця:", "Редагування", item.Unit);
                if (!string.IsNullOrEmpty(newUnit)) item.Unit = newUnit;
                catalog.Save();
                RefreshDataGrid(catalog.GetAll());
            }
            else
            {
                MessageBox.Show("Виберіть страву для редагування!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        // Кнопка видалення вибраної страви (на формі) - видаляє поточну страву з каталогу
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvMenu.CurrentRow != null)
            {
                string name = dgvMenu.CurrentRow.Cells["Name"].Value.ToString();
                var all = catalog.GetAll();
                var toRemove = all.Find(item => item.Name == name);
                if (toRemove != null)
                {
                    catalog.Remove(toRemove);
                    RefreshDataGrid(catalog.GetAll());
                    MessageBox.Show($"Страву '{name}' видалено!", "Видалення", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Виберіть страву для видалення!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        // Кнопка сортування - сортує страви за вибраними критеріями (назва або ціна) та оновлює таблицю
        private void btnSort_Click(object sender, EventArgs e)
        {
            string sortName = cmbName.SelectedItem?.ToString();
            string sortPrice = cmbPrice.SelectedItem?.ToString();

            if (sortName == "Від А до Я")
                RefreshDataGrid(catalog.SortByName());
            else if (sortName == "Від Я до А")
                RefreshDataGrid(catalog.SortByNameDescending());
            else if (sortPrice == "Від дешевих до дорогих")
                RefreshDataGrid(catalog.SortByPrice());
            else if (sortPrice == "Від дорогих до дешевих")
                RefreshDataGrid(catalog.SortByPriceDescending());
            else
                RefreshDataGrid(catalog.GetAll());
        }
        // Кнопка скидання сортування
        private void btnReset2_Click(object sender, EventArgs e)
        {
            cmbName.SelectedIndex = -1; // "Очищення сортування"
            cmbPrice.SelectedIndex = -1;
            RefreshDataGrid(catalog.GetAll());
        }
        // Подвійний клік для редагування страви
        private void dgvMenu_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string oldName = dgvMenu.Rows[e.RowIndex].Cells["Name"].Value.ToString();
                var item = catalog.GetAll().Find(x => x.Name == oldName);
                if (item == null) return;

                // Вікно для редагування
                string newName = Microsoft.VisualBasic.Interaction.InputBox("Нова назва:", "Редагування", item.Name);
                if (!string.IsNullOrEmpty(newName)) item.Name = newName;

                string newCategory = Microsoft.VisualBasic.Interaction.InputBox("Нова категорія:", "Редагування", item.Category);
                if (!string.IsNullOrEmpty(newCategory)) item.Category = newCategory;

                if (decimal.TryParse(Microsoft.VisualBasic.Interaction.InputBox("Нова ціна:", "Редагування", item.Price.ToString()), out decimal newPrice))
                    item.Price = newPrice;

                string newUnit = Microsoft.VisualBasic.Interaction.InputBox("Нова одиниця:", "Редагування", item.Unit);
                if (!string.IsNullOrEmpty(newUnit)) item.Unit = newUnit;

                catalog.Save();
                RefreshDataGrid(catalog.GetAll());
            }
        }

        // Меню hud - Файл
        private void hudNew_Click(object sender, EventArgs e)
        {
            // Запитуємо підтвердження у користувача
            DialogResult result = MessageBox.Show("Ви впевнені, що хочете створити нове меню? Всі поточні страви будуть видалені!",
                "Нове меню", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                // Очищаємо всі страви
                var allDishes = catalog.GetAll();
                foreach (var dish in allDishes)
                {
                    catalog.Remove(dish);
                }

                // Оновлюємо таблицю
                RefreshDataGrid(catalog.GetAll());

                // Показуємо повідомлення
                MessageBox.Show("Створено нове порожнє меню! Тепер ви можете додавати страви.",
                    "Нове меню", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        // Відкрити новий файл меню (замість поточного)
        private void hudOpen_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Text Files|*.txt";
            ofd.Title = "Відкрити меню";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                dataFile = ofd.FileName;
                catalog = new MenuCatalog(dataFile);
                catalog.Load();
                RefreshDataGrid(catalog.GetAll());
                MessageBox.Show("Меню завантажено!", "Відкриття", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        // Зберегти поточний файл меню
        private void hudSave_Click(object sender, EventArgs e)  // Зберегти (поточний файл)
        {
            catalog.Save();
            MessageBox.Show("Меню збережено у файл!", "Збереження", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        // Зберегти як (новий файл)
        private void hudSaveAs_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Text Files|*.txt";
            sfd.Title = "Зберегти меню як";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                dataFile = sfd.FileName;
                catalog.Save();
                MessageBox.Show("Меню збережено у новий файл!", "Збереження як", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        
        // Вихід з програми
        private void hudExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Меню hud - Правка
        // Додавання страви через меню (викликає ту ж функцію, що і кнопка на формі)
        private void hudAdd_Click(object sender, EventArgs e)
        {
            btnAdd_Click(sender, e);
        }
        // Видалення вибраної страви
        private void hudDelete_Click(object sender, EventArgs e)
        {
            if (dgvMenu.CurrentRow != null)
            {
                string name = dgvMenu.CurrentRow.Cells["Name"].Value.ToString();
                var all = catalog.GetAll();
                var toRemove = all.Find(item => item.Name == name);
                if (toRemove != null)
                {
                    catalog.Remove(toRemove);
                    RefreshDataGrid(catalog.GetAll());
                    MessageBox.Show($"Страву '{name}' видалено!", "Видалення", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Виберіть страву для видалення!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        // Редагування вибраної страви (викликає ту ж функцію, що і подвійний клік на рядку)
        private void hudEdit_Click(object sender, EventArgs e)
        {
            // Імітуємо подвійний клік на поточному рядку
            if (dgvMenu.CurrentRow != null)
            {
                int rowIndex = dgvMenu.CurrentRow.Index;
                dgvMenu_CellDoubleClick(sender, new DataGridViewCellEventArgs(0, rowIndex));
            }
            else
            {
                MessageBox.Show("Виберіть страву для редагування!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        // Сортування за назвою (кожне натискання змінює напрям сортування)
        private bool isNameAscending = true; // true = від А до Я, false = від Я до А
        private void hudSortName_Click(object sender, EventArgs e)
        {
            if (isNameAscending)
            {
                RefreshDataGrid(catalog.SortByName());           // А - Я
                isNameAscending = false;
            }
            else
            {
                RefreshDataGrid(catalog.SortByNameDescending()); // Я - А
                isNameAscending = true;
            }
        }
        // Сортування за ціною (кожне натискання змінює напрям сортування)
        private bool isPriceAscending = true; // true = від дешевих до дорогих, false = від дорогих до дешевих
        private void hudSortPrice_Click(object sender, EventArgs e)
        {
            if (isPriceAscending)
            {
                RefreshDataGrid(catalog.SortByPrice());           // від дешевих до дорогих 
                isPriceAscending = false;
            }
            else
            {
                RefreshDataGrid(catalog.SortByPriceDescending()); // від дорогих до дешевих
                isPriceAscending = true;
            }
        }
        // Пошук страви за назвою (відкриває діалогове вікно для введення назви та показує результати)
        private void hudFind_Click(object sender, EventArgs e)
        {
            string search = Microsoft.VisualBasic.Interaction.InputBox("Введіть назву страви для пошуку:", "Пошук");
            if (!string.IsNullOrEmpty(search))
            {
                var results = catalog.SearchByName(search);
                if (results.Count > 0)
                    RefreshDataGrid(results);
                else
                    MessageBox.Show("Страву не знайдено!", "Пошук", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Меню hud - Категорії
        // Відображення всіх страв
        private void hudEverything_Click(object sender, EventArgs e)
        {
            RefreshDataGrid(catalog.GetAll());
        }
        // Відображення страв категорії "Перші страви"
        private void hudFirstdish_Click(object sender, EventArgs e)
        {
            RefreshDataGrid(catalog.GetByCategory("Перші страви"));
        }
        // Відображення страв категорії "Другі страви"
        private void hudSeconddish_Click(object sender, EventArgs e)
        {
            RefreshDataGrid(catalog.GetByCategory("Другі страви"));
        }
        // Відображення страв категорії "Десерти"
        private void hudDessert_Click(object sender, EventArgs e)
        {
            RefreshDataGrid(catalog.GetByCategory("Десерти"));
        }
        // Відображення страв категорії "Напої"
        private void hudDrinks_Click(object sender, EventArgs e)
        {
            RefreshDataGrid(catalog.GetByCategory("Напої"));
        }

        // Меню hud - Допомога
        // Відображення інформації про програму та її функції
        private void hudAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Меню ресторану\nВерсія 1.0\nРозробив: Косік Владислав\n2026\n\nФункції:\n- Перегляд меню\n- Фільтрація за категоріями\n- Сортування за назвою/ціною\n- Додавання/видалення страв\n- Пошук страв\n- Збереження/завантаження", "Про програму", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        // Відображення інструкції користувача
        private void hudHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("ІНСТРУКЦІЯ КОРИСТУВАЧА\n\n" +
                "1. Виберіть категорію (Перші страви, Другі страви, Десерти, Напої)\n" +
                "2. Натисніть 'Сортувати' для сортування за назвою або ціною\n" +
                "3. Для додавання страви заповніть поля та натисніть 'Додати'\n" +
                "4. Для видалення страви – виберіть її в таблиці та натисніть 'Видалити'\n" +
                "5. Меню автоматично зберігається у файл menu.txt\n" +
                "6. Використовуйте меню 'Файл' для відкриття/збереження", "Інструкція", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}