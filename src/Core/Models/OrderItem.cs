namespace Core.Models;

public record OrderItem(long Id, long OrderId, long ProductId, int Quantity, bool Deleted);