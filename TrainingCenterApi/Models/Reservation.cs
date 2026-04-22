using System.ComponentModel.DataAnnotations;

namespace TrainingCenterApi.Models;

public class Reservation : IValidatableObject
{
    public int Id { get; set; }

    [Range(1, int.MaxValue)]
    public int RoomId { get; set; }

    [Required]
    [MinLength(1)]
    [RegularExpression(@".*\S.*", ErrorMessage = "OrganizerName nie moze byc puste.")]
    public string OrganizerName { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    [RegularExpression(@".*\S.*", ErrorMessage = "Topic nie moze byc puste.")]
    public string Topic { get; set; } = string.Empty;

    public DateOnly Date { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    [Required]
    [MinLength(1)]
    [RegularExpression(@".*\S.*", ErrorMessage = "Status nie moze byc pusty.")]
    public string Status { get; set; } = "planned";

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndTime <= StartTime)
        {
            yield return new ValidationResult(
                "EndTime musi byc pozniejsze niz StartTime.",
                new[] { nameof(EndTime), nameof(StartTime) });
        }
    }
}
