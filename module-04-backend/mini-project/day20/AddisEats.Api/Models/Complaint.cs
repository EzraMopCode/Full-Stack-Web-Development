namespace AddisEats.Api.Models;

public class Complaint
{
    public int Id { get; init; }
    public int OrderId { get; init; }
    public string Text { get; init; } = "";
    // Stored immediately, unclassified: the complaint is safe
    // before any model is contacted.
    public string Category { get; set; } = "Other";
    public double Confidence { get; set; }
    public DateTime RaisedOnUtc { get; init; } = DateTime.UtcNow;
}
