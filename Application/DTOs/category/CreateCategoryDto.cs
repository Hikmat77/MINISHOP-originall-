using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class CreateCategoryDto
{
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Name {get; set;}=string.Empty;
}
