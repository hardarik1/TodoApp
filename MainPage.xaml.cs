using System.Collections.ObjectModel;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TodoApp;

public partial class MainPage : ContentPage
{
    public ObservableCollection<TaskItem> Tasks { get; set; }
    private readonly string _filePath;

    public MainPage()
    {
        InitializeComponent();
        _filePath = Path.Combine(FileSystem.AppDataDirectory, "tasks.json");
        Tasks = new ObservableCollection<TaskItem>();
        TasksListView.ItemsSource = Tasks;

        LoadTasks();
    }

    private void AddButton_Clicked(object sender, EventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(TaskEntry.Text))
        {
            var newTask = new TaskItem
            {
                Title = TaskEntry.Text,
                IsCompleted = false
            };

            // Назначаем команду удаления
            newTask.DeleteCommand = new Command(() => RemoveTask(newTask));

            Tasks.Add(newTask);
            TaskEntry.Text = string.Empty;
        }
    }

    private void RemoveTask(TaskItem task)
    {
        Tasks.Remove(task);
    }

    private async void SaveButton_Clicked(object sender, EventArgs e)
    {
        await SaveTasks();
        await DisplayAlert("Сохранено", "Задачи сохранены в файл", "OK");
    }

    private async Task SaveTasks()
    {
        // Преобразуем ObservableCollection в List для сериализации
        var list = Tasks.ToList();
        string json = JsonSerializer.Serialize(list);
        await File.WriteAllTextAsync(_filePath, json);
    }

    private async void LoadTasks()
    {
        if (File.Exists(_filePath))
        {
            string json = await File.ReadAllTextAsync(_filePath);
            // Десериализуем в List, затем преобразуем в ObservableCollection
            var list = JsonSerializer.Deserialize<List<TaskItem>>(json);

            if (list != null)
            {
                Tasks.Clear();
                foreach (var item in list)
                {
                    // Восстанавливаем команду удаления
                    item.DeleteCommand = new Command(() => RemoveTask(item));
                    Tasks.Add(item);
                }
            }
        }
    }
}

// Класс задачи
public class TaskItem
{
    public string Title { get; set; }
    public bool IsCompleted { get; set; }

    [JsonIgnore]  // Не сохраняем команду в JSON
    public Command DeleteCommand { get; set; }
}