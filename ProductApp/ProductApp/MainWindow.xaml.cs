using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ProductApp
{
    public partial class MainWindow : Window
    {
        // Коллекция всех товаров
        private ObservableCollection<Product> _allProducts = new();
        private ObservableCollection<Product> _visibleProducts = new();

        public MainWindow()
        {
            InitializeComponent();
            ProductsList.ItemsSource = _visibleProducts;
            UpdateStatus("Готово к работе");
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            // Проверка названия
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                ShowError("Введите название товара.");
                return;
            }

            // Проверка категории
            if (CategoryBox.SelectedItem is not ComboBoxItem catItem)
            {
                ShowError("Выберите категорию.");
                return;
            }

            // Проверка цены
            if (!decimal.TryParse(PriceBox.Text, out decimal price) || price < 0)
            {
                ShowError("Цена должна быть положительным числом.");
                return;
            }

            // Проверка количества
            if (!int.TryParse(QuantityBox.Text, out int qty) || qty < 0)
            {
                ShowError("Количество должно быть целым неотрицательным числом.");
                return;
            }

            var product = new Product
            {
                Name = NameBox.Text.Trim(),
                Category = catItem.Content.ToString()!,
                Price = price,
                Quantity = qty
            };

            _allProducts.Add(product);
            ApplyFilter();

            // Очистка полей
            NameBox.Clear();
            PriceBox.Clear();
            QuantityBox.Clear();
            CategoryBox.SelectedIndex = -1;
            NameBox.Focus();

            UpdateStatus($"Товар «{product.Name}» успешно добавлен.");
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsList.SelectedItem is not Product p)
            {
                ShowError("Выберите товар в списке для удаления.");
                return;
            }

            _allProducts.Remove(p);
            ApplyFilter();
            UpdateStatus($"Товар «{p.Name}» удалён.");
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            string query = SearchBox.Text.Trim().ToLower();
            _visibleProducts.Clear();

            var filtered = string.IsNullOrEmpty(query)
                ? _allProducts
                : _allProducts.Where(p => p.Name.ToLower().Contains(query)
                                       || p.Category.ToLower().Contains(query));

            foreach (var p in filtered)
                _visibleProducts.Add(p);

            UpdateStatus($"Показано товаров: {_visibleProducts.Count}");
        }

        private void ShowError(string message)
        {
            StatusText.Foreground = System.Windows.Media.Brushes.Red;
            StatusText.Text = "Ошибка: " + message;
        }

        private void UpdateStatus(string message)
        {
            StatusText.Foreground = System.Windows.Media.Brushes.DarkGreen;
            StatusText.Text = message;
        }
    }
}