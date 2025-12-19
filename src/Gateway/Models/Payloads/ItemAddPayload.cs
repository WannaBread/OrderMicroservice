namespace Gateway.Models.Payloads;

public record ItemAddPayload(long ProductId, int Quantity) : Payload;