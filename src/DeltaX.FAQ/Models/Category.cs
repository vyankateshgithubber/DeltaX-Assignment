namespace DeltaX.FAQ.Models;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public ICollection<FAQ> FAQs { get; set; } = new List<FAQ>();
}