namespace Gateway.Models.Payloads;

public record ChangeStateInProcessPayload(string ProcessMessage) : Payload;
