
namespace DeltaX.FAQ.Models;

public class FAQTag
{
    public int FAQId { get; set; }
    public FAQ? FAQ { get; set; }
    public int TagId { get; set; }
    public Tag? Tag { get; set; }
}
