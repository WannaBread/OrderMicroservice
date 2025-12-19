namespace Core.Models.Filters;

public class OrderFilter
{
    public IEnumerable<int>? Ids { get; set; }

    public OrderState? OrderState { get; set; }

    public string? OrderCreator { get; set; }
}