namespace TaskTracker.Api.Entities;

public class AppUser
{
    public int Id { get; set; }
    public string Username { get; set; }
    public string PasswordHash { get; set; }
    public List<AppTask> AppTasks { get; set; }
}