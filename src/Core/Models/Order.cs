namespace Core.Models;

public record Order(long Id, OrderState State, DateTime OrderCreatedAt, string OrderCreatedBy);