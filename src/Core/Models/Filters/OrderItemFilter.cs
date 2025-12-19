namespace Core.Models.Filters;

public class OrderItemFilter
{
    public IEnumerable<int>? OrderIds { get; set; }

    public IEnumerable<int>? ProductIds { get; set; }

    public bool? IsDeleted { get; set; }
}