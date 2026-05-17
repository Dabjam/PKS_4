using System.ComponentModel.DataAnnotations;

namespace PKS_4.Models;

public class City
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Region { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int Population { get; set; }

    [Required]
    public string History { get; set; } = string.Empty;

    [Display(Name = "Герб")]
    public string CoatOfArmsUrl { get; set; } = string.Empty;

    [Display(Name = "Фотография")]
    public string PhotoUrl { get; set; } = string.Empty;

    public ICollection<Attraction> Attractions { get; set; } = new List<Attraction>();
}
