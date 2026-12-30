namespace TaskTracker.Api.Entities;

public class AppTask
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    
    // Yeni Eklenen Öncelik ve Son Tarih Alanları
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public DateTime? DueDate { get; set; }

    public int CategoryId { get; set; }
    public Category Category { get; set; }
    
    // YENİ: Kullanıcı İlişkisi
    public int AppUserId { get; set; }
    public AppUser AppUser { get; set; }
}