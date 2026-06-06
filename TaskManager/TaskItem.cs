using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TaskManager
{
    public class TaskItem : INotifyPropertyChanged
    {
        private string _text;
        private bool _isCompleted;
        private DateTime _createdAt;

        public string Text
        {
            get => _text;
            set { _text = value; OnPropertyChanged(); }
        }

        public bool IsCompleted
        {
            get => _isCompleted;
            set { _isCompleted = value; OnPropertyChanged(); OnPropertyChanged(nameof(TextDecoration)); }
        }

        public DateTime CreatedAt
        {
            get => _createdAt;
            set { _createdAt = value; OnPropertyChanged(); }
        }

        public string TextDecoration => IsCompleted ? "Strikethrough" : "None";

        public string CreatedAtFormatted => CreatedAt.ToString("dd.MM.yyyy HH:mm");

        public TaskItem(string text)
        {
            Text = text;
            IsCompleted = false;
            CreatedAt = DateTime.Now;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}