namespace TaskTracker.Api.Entities;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; }
    public List<AppTask> AppTasks { get; set; }
}