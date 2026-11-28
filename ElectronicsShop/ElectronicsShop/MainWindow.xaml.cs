using ElectronicsShop.Data;
using System.Linq;
using System.Windows;

namespace ElectronicsShop
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Загружаем товары из БД
            using var db = new AppDbContext();
            var products = db.Products.Where(p => p.IsActive).ToList();

            // Передаем их в каталог на экране
            ProductsList.ItemsSource = products;
        }
    }
}