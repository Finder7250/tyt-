using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TaskFlow.Models
{
    // ===== МОДЕЛЬ ЗАДАЧИ =====
    public class TaskItem : INotifyPropertyChanged
    {
        private string _title = "";
        private string _priority = "Средний";
        private bool _isCompleted;

        public Guid Id { get; } = Guid.NewGuid();

        public string Title
        {
            get { return _title; }
            set
            {
                if (_title == value) return;
                _title = value;
                OnPropertyChanged();
            }
        }

        public string Priority
        {
            get { return _priority; }
            set
            {
                if (_priority == value) return;
                _priority = value;
                OnPropertyChanged();
            }
        }

        public bool IsCompleted
        {
            get { return _isCompleted; }
            set
            {
                if (_isCompleted == value) return;
                _isCompleted = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}