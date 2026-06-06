using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace TaskManager
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private string _newTaskText;
        private ObservableCollection<TaskItem> _tasks;

        public MainViewModel()
        {
            Tasks = new ObservableCollection<TaskItem>();
            AddTaskCommand = new RelayCommand(AddTask);
            DeleteTaskCommand = new RelayCommand<TaskItem>(DeleteTask);
        }

        public ObservableCollection<TaskItem> Tasks
        {
            get => _tasks;
            set { _tasks = value; OnPropertyChanged(); }
        }

        public string NewTaskText
        {
            get => _newTaskText;
            set { _newTaskText = value; OnPropertyChanged(); }
        }

        public int TotalTasks => Tasks.Count;
        public int ActiveTasks => Tasks.Count - CompletedTasks;
        public int CompletedTasks
        {
            get
            {
                int count = 0;
                foreach (var task in Tasks)
                    if (task.IsCompleted) count++;
                return count;
            }
        }

        public ICommand AddTaskCommand { get; }
        public ICommand DeleteTaskCommand { get; }

        private void AddTask()
        {
            if (string.IsNullOrWhiteSpace(NewTaskText)) return;

            var task = new TaskItem(NewTaskText.Trim());
            task.PropertyChanged += (s, e) => UpdateStats();
            Tasks.Add(task);
            NewTaskText = string.Empty;
            UpdateStats();
        }

        private void DeleteTask(TaskItem task)
        {
            if (task != null)
            {
                task.PropertyChanged -= (s, e) => UpdateStats();
                Tasks.Remove(task);
                UpdateStats();
            }
        }

        private void UpdateStats()
        {
            OnPropertyChanged(nameof(TotalTasks));
            OnPropertyChanged(nameof(ActiveTasks));
            OnPropertyChanged(nameof(CompletedTasks));
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool> _canExecute;

        public RelayCommand(Action execute, Func<bool> canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object parameter) => _canExecute == null || _canExecute();
        public void Execute(object parameter) => _execute();
    }

    public class RelayCommand<T> : ICommand
    {
        private readonly Action<T> _execute;
        private readonly Func<T, bool> _canExecute;

        public RelayCommand(Action<T> execute, Func<T, bool> canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object parameter) => _canExecute == null || _canExecute((T)parameter);
        public void Execute(object parameter) => _execute((T)parameter);
    }
}