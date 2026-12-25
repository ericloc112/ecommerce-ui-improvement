using System.ComponentModel.DataAnnotations;

namespace _87232020170_LeTriLoc.Models;

public class Genre
{
    [Key]
    public int ID { get; set; }

    [Display(Name = "Tên")]
    [Required]
    [StringLength(200)]
    public string Name { get; set; }

    public bool IsActive { get; set; } = true;

    public virtual IList<Movie> Movies { get; set; }
}