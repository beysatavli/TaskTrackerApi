using System.ComponentModel.DataAnnotations;

namespace TaskTracker.Api.Dtos;

public class CreateCategoryDto
{
    [Required(ErrorMessage = "Kategori adı boş bırakılamaz.")]
    [MaxLength(50, ErrorMessage = "Kategori adı en fazla 50 karakter olabilir.")]
    public string Name { get; set; }
}