
namespace DeltaX.FAQ.Models;

public class Tag
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public ICollection<FAQTag> FAQTags { get; set; } = new List<FAQTag>();
}
