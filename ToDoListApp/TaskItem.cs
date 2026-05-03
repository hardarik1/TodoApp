namespace ToDoListApp
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int Priority { get; set; }
        public string Category { get; set; }
        public bool IsCompleted { get; set; }
    }
}
