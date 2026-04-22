using System.ComponentModel.DataAnnotations;

namespace TrainingCenterApi.Models;

public class Room
{
    public int Id { get; set; }

    [Required]
    [MinLength(1)]
    [RegularExpression(@".*\S.*", ErrorMessage = "Name nie moze byc puste.")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    [RegularExpression(@".*\S.*", ErrorMessage = "BuildingCode nie moze byc puste.")]
    public string BuildingCode { get; set; } = string.Empty;

    public int Floor { get; set; }

    [Range(1, int.MaxValue)]
    public int Capacity { get; set; }

    public bool HasProjector { get; set; }

    public bool IsActive { get; set; }
}
