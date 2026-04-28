namespace Multi_user_Task_App.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Owner { get; set; }
        public string Status { get; set; } // "New" or "Done"
    }
}
