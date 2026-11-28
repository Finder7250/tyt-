using System.Windows;
using System.Windows.Input;
using GameVault.Models;
using GameVault.ViewModels;

namespace GameVault
{
    public partial class MainWindow : Window
    {
        private MainViewModel VM { get { return (MainViewModel)DataContext; } }

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Card_Click(object sender, MouseButtonEventArgs e)
        {
            FrameworkElement fe = sender as FrameworkElement;
            if (fe != null)
            {
                Item it = fe.DataContext as Item;
                if (it != null) VM.SelectedItem = it;
            }
        }

        private void Favorite_Click(object sender, RoutedEventArgs e)
        {
            if (VM.SelectedItem != null)
                VM.SelectedItem.IsFavorite = !VM.SelectedItem.IsFavorite;
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (VM.SelectedItem != null)
            {
                VM.AllItems.Remove(VM.SelectedItem);
                VM.SelectedItem = null;
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            VM.AllItems.Add(new Item
            {
                Name = "Новый предмет",
                Type = "Модуль",
                Rarity = Rarity.Common,
                Cost = 100,
                Icon = "❓",
                Description = "Описание нового предмета.",
                Power = 30
            });
        }
    }
}