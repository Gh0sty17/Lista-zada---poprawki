using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Windows;

namespace Zadanie
{
    public partial class MainWindow : Window
    {
        private const string SaveFile = "tasks.json";
        public ObservableCollection<TaskItem> Tasks { get; set; }

        public MainWindow()
        {
            InitializeComponent();
            Tasks = LoadTasks();
            DataContext = this;
        }

        private void AddTask_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(TaskInput.Text))
            {
                Tasks.Add(new TaskItem { Text = TaskInput.Text, IsDone = false });
                TaskInput.Clear();
            }
        }

        private void DeleteTask_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement element && element.DataContext is TaskItem task)
                Tasks.Remove(task);
        }
        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            var json = JsonSerializer.Serialize(Tasks);
            File.WriteAllText(SaveFile, json);
        }
        private ObservableCollection<TaskItem> LoadTasks()
        {
            if (File.Exists(SaveFile))
            {
                var json = File.ReadAllText(SaveFile);
                var list = JsonSerializer.Deserialize<ObservableCollection<TaskItem>>(json);
                if (list != null)
                    return list;
            }
            return new ObservableCollection<TaskItem>();
        }
    }
}