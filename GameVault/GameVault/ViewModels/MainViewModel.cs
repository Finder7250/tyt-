using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Data;
using GameVault.Models;

namespace GameVault.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Item> AllItems { get; private set; }
        public ICollectionView FilteredItems { get; private set; }

        private Item _selected;
        public Item SelectedItem
        {
            get { return _selected; }
            set
            {
                if (_selected != null) _selected.IsSelected = false;
                _selected = value;
                if (_selected != null) _selected.IsSelected = true;
                OnPropertyChanged();
                OnPropertyChanged("HasSelection");
            }
        }

        public bool HasSelection { get { return SelectedItem != null; } }

        private string _search;
        public string SearchText
        {
            get { return _search; }
            set { _search = value; OnPropertyChanged(); FilteredItems.Refresh(); }
        }

        private string _typeFilter;
        public string TypeFilter
        {
            get { return _typeFilter; }
            set { _typeFilter = value; OnPropertyChanged(); FilteredItems.Refresh(); }
        }

        private string _rarityFilter;
        public string RarityFilter
        {
            get { return _rarityFilter; }
            set { _rarityFilter = value; OnPropertyChanged(); FilteredItems.Refresh(); }
        }

        public string[] Types { get; private set; }
        public string[] Rarities { get; private set; }

        public MainViewModel()
        {
            AllItems = new ObservableCollection<Item>();
            Types = new[] { "Все", "Оружие", "Броня", "Расходник", "Модуль" };
            Rarities = new[] { "Все", "Обычный", "Редкий", "Эпический", "Легендарный" };
            _search = "";
            _typeFilter = "Все";
            _rarityFilter = "Все";

            LoadSampleData();

            FilteredItems = CollectionViewSource.GetDefaultView(AllItems);
            FilteredItems.Filter = FilterItem;
        }

        private bool FilterItem(object obj)
        {
            Item it = obj as Item;
            if (it == null) return false;

            if (!string.IsNullOrWhiteSpace(SearchText) &&
                it.Name.ToLower().IndexOf(SearchText.ToLower()) < 0) return false;
            if (TypeFilter != "Все" && it.Type != TypeFilter) return false;
            if (RarityFilter != "Все" && RarityToRu(it.Rarity) != RarityFilter) return false;
            return true;
        }

        public static string RarityToRu(Rarity r)
        {
            switch (r)
            {
                case Rarity.Common: return "Обычный";
                case Rarity.Rare: return "Редкий";
                case Rarity.Epic: return "Эпический";
                case Rarity.Legendary: return "Легендарный";
                default: return "Обычный";
            }
        }

        private void LoadSampleData()
        {
            AllItems.Add(new Item { Name = "Плазменный клинок", Type = "Оружие", Rarity = Rarity.Legendary, Cost = 15000, Icon = "⚔", Description = "Режет броню как масло.", Power = 95 });
            AllItems.Add(new Item { Name = "Имплант \"Око\"", Type = "Модуль", Rarity = Rarity.Epic, Cost = 7200, Icon = "👁", Description = "Ночное зрение + тепловизор.", Power = 78 });
            AllItems.Add(new Item { Name = "Стимулятор", Type = "Расходник", Rarity = Rarity.Common, Cost = 150, Icon = "💉", Description = "Восстанавливает 50 HP.", Power = 20 });
            AllItems.Add(new Item { Name = "Броня \"Титан\"", Type = "Броня", Rarity = Rarity.Rare, Cost = 3400, Icon = "🛡", Description = "Прочная композитная броня.", Power = 60 });
            AllItems.Add(new Item { Name = "Дрон-разведчик", Type = "Модуль", Rarity = Rarity.Epic, Cost = 9800, Icon = "🛸", Description = "Автономный дрон-шпион.", Power = 82 });
            AllItems.Add(new Item { Name = "Импульсный пистолет", Type = "Оружие", Rarity = Rarity.Rare, Cost = 4100, Icon = "🔫", Description = "Стандартное оружие наёмника.", Power = 55 });
            AllItems.Add(new Item { Name = "Нано-аптечка", Type = "Расходник", Rarity = Rarity.Rare, Cost = 800, Icon = "🧪", Description = "Мгновенное лечение.", Power = 40 });
            AllItems.Add(new Item { Name = "Экзо-скелет", Type = "Броня", Rarity = Rarity.Legendary, Cost = 22000, Icon = "🦾", Description = "Усиливает силу в 3 раза.", Power = 98 });
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string n = "")
        {
            PropertyChangedEventHandler h = PropertyChanged;
            if (h != null) h(this, new PropertyChangedEventArgs(n));
        }
    }
}