using System.ComponentModel.DataAnnotations;

namespace AddisEats.Api.Models.Dtos;

public class CreateComplaintRequest
{
    [Required(ErrorMessage = "Complaint text is required.")]
    [StringLength(1000, MinimumLength = 3,
        ErrorMessage = "Complaint text must be 3 to 1000 characters.")]
    public string Text { get; set; } = "";
}

public record ComplaintDto(int Id, int OrderId, string Category);
