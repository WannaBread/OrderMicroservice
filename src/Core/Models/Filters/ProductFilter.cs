namespace Core.Models.Filters;

public class ProductFilter
{
    public IEnumerable<int>? Ids { get; set; }

    public decimal? MinPrice { get; set; }

    public decimal? MaxPrice { get; set; }

    public string? NameSubstring { get; set; }
}