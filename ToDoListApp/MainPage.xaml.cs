using System.Collections.ObjectModel;

namespace ToDoListApp;

public partial class MainPage : ContentPage
{
    private TaskManager _taskManager;
    private ObservableCollection<TaskItem> _tasksView;
    private string _currentFilter = null;

    public MainPage()
    {
        InitializeComponent();
        _taskManager = new TaskManager();
        _tasksView = new ObservableCollection<TaskItem>();
        TasksCollectionView.ItemsSource = _tasksView;
        CategoryPicker.SelectedIndex = 0;
    }

    // Валидация приоритета на лету
    private void OnPriorityTextChanged(object sender, TextChangedEventArgs e)
    {
        if (!string.IsNullOrEmpty(e.NewTextValue))
        {
            if (int.TryParse(e.NewTextValue, out int priority))
            {
                if (priority < 1)
                    PriorityEntry.Text = "1";
                else if (priority > 5)
                    PriorityEntry.Text = "5";
            }
        }
    }

    // ТОЧКА ОСТАНОВА ДЛЯ ОТЛАДКИ - установите breakpoint здесь
    private async void OnAddClicked(object sender, EventArgs e)
    {
        // ТОЧКА ОСТАНОВА: F9 на этой строке

        try
        {
            string title = TitleEntry.Text;
            string priorityText = PriorityEntry.Text;
            string category = CategoryPicker.SelectedItem?.ToString() ?? "Работа";
            bool isCompleted = CompletedCheckBox.IsChecked;

            if (!int.TryParse(priorityText, out int priority))
            {
                ResultLabel.Text = "Ошибка: Введите число от 1 до 5!";
                return;
            }

            int nextId = _taskManager.GetNextId();
            _taskManager.AddTask(nextId, title, priority, category, isCompleted);

            UpdateTasksView();

            TitleEntry.Text = string.Empty;
            PriorityEntry.Text = string.Empty;
            CompletedCheckBox.IsChecked = false;
            CategoryPicker.SelectedIndex = 0;

            ResultLabel.Text = $"Задача \"{title}\" добавлена!";
        }
        catch (Exception ex)
        {
            ResultLabel.Text = ex.Message;
        }
    }

    private void OnFilterClicked(object sender, EventArgs e)
    {
        DisplayActionSheet("Фильтр по категории", "Отмена", null, "Все", "Работа", "Личное", "Учёба")
            .ContinueWith(task =>
            {
                string result = task.Result;
                if (result == "Отмена" || string.IsNullOrEmpty(result)) return;

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    if (result == "Все")
                        _currentFilter = null;
                    else
                        _currentFilter = result;

                    UpdateTasksView();
                    ResultLabel.Text = _currentFilter == null ? "Все задачи" : $"Фильтр: {_currentFilter}";
                });
            });
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        try
        {
            string filePath = Path.Combine(FileSystem.AppDataDirectory, "tasks.json");
            await _taskManager.SaveTasksToFile(filePath);
            ResultLabel.Text = $"Сохранено {_taskManager.Tasks.Count} задач";
        }
        catch (Exception ex)
        {
            ResultLabel.Text = $"Ошибка: {ex.Message}";
        }
    }

    private async void OnLoadClicked(object sender, EventArgs e)
    {
        try
        {
            string filePath = Path.Combine(FileSystem.AppDataDirectory, "tasks.json");
            await _taskManager.LoadTasksFromFile(filePath);
            UpdateTasksView();
            ResultLabel.Text = $"Загружено {_taskManager.Tasks.Count} задач";
        }
        catch (Exception ex)
        {
            ResultLabel.Text = $"Ошибка: {ex.Message}";
        }
    }

    private void UpdateTasksView()
    {
        _tasksView.Clear();

        List<TaskItem> tasksToShow;
        if (string.IsNullOrEmpty(_currentFilter))
            tasksToShow = _taskManager.GetAllTasks();
        else
            tasksToShow = _taskManager.FilterByCategory(_currentFilter);

        foreach (var task in tasksToShow)
            _tasksView.Add(task);
    }
}