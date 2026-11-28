using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using TaskFlow.Models;

namespace TaskFlow.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<TaskItem> Tasks { get; } = new ObservableCollection<TaskItem>();

        // ===== ПОЛЯ ВВОДА / ФИЛЬТРОВ =====
        private string _newTitle = "";
        public string NewTitle
        {
            get { return _newTitle; }
            set { _newTitle = value; OnPropertyChanged(); }
        }

        private string _newPriority = "Средний";
        public string NewPriority
        {
            get { return _newPriority; }
            set { _newPriority = value; OnPropertyChanged(); }
        }

        public string[] Priorities { get; } = { "Низкий", "Средний", "Высокий" };

        private string _searchText = "";
        public string SearchText
        {
            get { return _searchText; }
            set { _searchText = value; OnPropertyChanged(); RefreshView(); }
        }

        private string _filterMode = "Все";
        public string FilterMode
        {
            get { return _filterMode; }
            set { _filterMode = value; OnPropertyChanged(); RefreshView(); }
        }

        public int TotalCount { get { return Tasks.Count; } }
        public int ActiveCount { get { return Tasks.Count(t => !t.IsCompleted); } }
        public int DoneCount { get { return Tasks.Count(t => t.IsCompleted); } }

        public ObservableCollection<TaskItem> View { get; } = new ObservableCollection<TaskItem>();

        // ===== КОМАНДЫ =====
        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand FilterCommand { get; }

        public MainViewModel()
        {
            AddCommand = new RelayCommand(AddTask);
            DeleteCommand = new RelayCommand(DeleteTask);
            FilterCommand = new RelayCommand(ApplyFilter);

            Tasks.CollectionChanged += (s, e) => { RefreshView(); UpdateStats(); };
        }

        private void AddTask(object parameter)
        {
            if (string.IsNullOrWhiteSpace(NewTitle)) return;

            var t = new TaskItem { Title = NewTitle.Trim(), Priority = NewPriority };
            t.PropertyChanged += (s, e) => { RefreshView(); UpdateStats(); };
            Tasks.Add(t);

            NewTitle = "";
        }

        private void DeleteTask(object parameter)
        {
            var item = parameter as TaskItem;
            if (item != null) Tasks.Remove(item);
        }

        private void ApplyFilter(object parameter)
        {
            FilterMode = parameter as string ?? "Все";
        }

        private void RefreshView()
        {
            View.Clear();
            var q = Tasks.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(SearchText))
                q = q.Where(t => t.Title.ToLower().Contains(SearchText.ToLower()));

            if (FilterMode == "Активные")
                q = q.Where(t => !t.IsCompleted);
            else if (FilterMode == "Выполненные")
                q = q.Where(t => t.IsCompleted);

            foreach (var t in q) View.Add(t);
        }

        private void UpdateStats()
        {
            OnPropertyChanged("TotalCount");
            OnPropertyChanged("ActiveCount");
            OnPropertyChanged("DoneCount");
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action<object> _exec;
        public RelayCommand(Action<object> exec) { _exec = exec; }

        public bool CanExecute(object parameter) { return true; }
        public void Execute(object parameter) { _exec(parameter); }

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
    }
}