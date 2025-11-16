namespace DeltaX.FAQ.Models;

public class FAQ
{
    public int Id { get; set; }
    public string Question { get; set; } = null!;
    public string? Answer { get; set; }
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
    public int CreatedById { get; set; }
    public User? CreatedBy { get; set; }
    public int? UpdatedById { get; set; }
    public User? UpdatedBy { get; set; }
    public ICollection<FAQTag> FAQTags { get; set; } = new List<FAQTag>();
}