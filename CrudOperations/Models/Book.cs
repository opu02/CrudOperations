using System.ComponentModel.DataAnnotations;

namespace CrudOperations.Models;

public partial class Book
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "ISBN is required.")]
    public string Isbn { get; set; } = null!;

    [Required(ErrorMessage = "Price is required.")]
    [Range(0.01, 9999.99)]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Author is required.")]
    public int AuthorId { get; set; }

    public virtual Author Author { get; set; } = null!;
}