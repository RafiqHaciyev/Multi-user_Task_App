namespace Multi_user_Task_App.Models
{
    public static class TaskStore
    {
        public static List<TaskItem> Tasks = new List<TaskItem>
        {
            new TaskItem { Id = 1, Title = "Fix login bug", Owner = "user1", Status = "New" },
            new TaskItem { Id = 2, Title = "Write report", Owner = "user2", Status = "Done" },
            new TaskItem { Id = 3, Title = "Deploy app", Owner = "user1", Status = "New" },
            new TaskItem { Id = 4, Title = "Review PR", Owner = "admin", Status = "New" },
        };
    }
}