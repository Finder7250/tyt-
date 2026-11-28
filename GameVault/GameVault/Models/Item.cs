using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace GameVault.Models
{
    public enum Rarity { Common, Rare, Epic, Legendary }

    public class Item : INotifyPropertyChanged
    {
        private bool _isFavorite;
        private bool _isSelected;

        public string Name { get; set; }
        public string Type { get; set; }
        public Rarity Rarity { get; set; }
        public int Cost { get; set; }
        public string Description { get; set; }
        public string Icon { get; set; }
        public int Power { get; set; }

        public Item()
        {
            Name = "";
            Type = "";
            Description = "";
            Icon = "📦";
            Power = 50;
        }

        public bool IsFavorite
        {
            get { return _isFavorite; }
            set { _isFavorite = value; OnPropertyChanged(); }
        }

        public bool IsSelected
        {
            get { return _isSelected; }
            set { _isSelected = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string n = "")
        {
            PropertyChangedEventHandler h = PropertyChanged;
            if (h != null) h(this, new PropertyChangedEventArgs(n));
        }
    }
}