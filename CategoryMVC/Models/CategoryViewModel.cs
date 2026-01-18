using System.ComponentModel.DataAnnotations;

namespace CategoryMVC.Models;

public class CategoryViewModel
{
    public int CategoryId { get; set; }
    [Required(ErrorMessage = "O nome da categoria é obrigatório.")]
    public string Name { get; set; } = string.Empty;
    [Required]
    [Display(Name = "Imagem")]
    public string ImageUrl { get; set; } = string.Empty;
}
