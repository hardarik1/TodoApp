using System.Text.Json;

namespace ToDoListApp
{
    public class TaskManager
    {
        public List<TaskItem> Tasks { get; set; } = new List<TaskItem>();

        // Добавление задачи с валидацией
        public void AddTask(int id, string title, int priority, string category, bool isCompleted)
        {
            // НЕГАТИВНЫЙ ТЕСТ: пустое название
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Название задачи не может быть пустым!");

            // ГРАНИЧНЫЕ ТЕСТЫ: приоритет 1-5
            if (priority < 1 || priority > 5)
                throw new ArgumentException("Приоритет должен быть от 1 до 5!");

            // ПОЗИТИВНЫЙ ТЕСТ: если всё ок - добавляем
            Tasks.Add(new TaskItem
            {
                Id = id,
                Title = title.Trim(),
                Priority = priority,
                Category = category,
                IsCompleted = isCompleted
            });
        }

        // Фильтрация по категории
        public List<TaskItem> FilterByCategory(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
                return Tasks.ToList();

            return Tasks.Where(t => t.Category == category).ToList();
        }

        // Получить все задачи + сортировка по приоритету
        public List<TaskItem> GetAllTasks()
        {
            return Tasks.OrderByDescending(t => t.Priority).ThenBy(t => t.Id).ToList();
        }

        // Следующий ID
        public int GetNextId()
        {
            if (!Tasks.Any()) return 1;
            return Tasks.Max(t => t.Id) + 1;
        }

        // Сохранение в JSON
        public async Task SaveTasksToFile(string filePath)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(Tasks, options);
            await File.WriteAllTextAsync(filePath, jsonString);
        }

        // Загрузка из JSON
        public async Task LoadTasksFromFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                Tasks.Clear();
                return;
            }

            string jsonString = await File.ReadAllTextAsync(filePath);
            var loadedTasks = JsonSerializer.Deserialize<List<TaskItem>>(jsonString);
            Tasks = loadedTasks ?? new List<TaskItem>();
        }
    }
}