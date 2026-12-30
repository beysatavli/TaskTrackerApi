using System.ComponentModel.DataAnnotations;
using TaskTracker.Api.Entities;

namespace TaskTracker.Api.Dtos;

public class UpdateTaskDto
{
    [Required]
    public int Id { get; set; }

    [Required(ErrorMessage = "Başlık alanı zorunludur.")]
    [MinLength(3, ErrorMessage = "Başlık en az 3 karakter olmalıdır.")]
    public string Title { get; set; }

    public string Description { get; set; }
    public bool IsCompleted { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir kategori seçilmelidir.")]
    public int CategoryId { get; set; }
    
    public TaskPriority Priority { get; set; }
    public DateTime? DueDate { get; set; }
}