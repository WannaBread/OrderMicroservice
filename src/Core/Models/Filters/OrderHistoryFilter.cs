namespace Core.Models.Filters;

public class OrderHistoryFilter
{
    public IEnumerable<long>? OrderIds { get; set; }

    public OrderHistoryItemKind? OrderHistoryItemKind { get; set; }
}