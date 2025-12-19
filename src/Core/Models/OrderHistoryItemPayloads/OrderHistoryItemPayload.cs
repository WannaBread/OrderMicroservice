using System.Text.Json.Serialization;

namespace Core.Models.OrderHistoryItemPayloads;

[JsonDerivedType(typeof(ItemAddedPayload), typeDiscriminator: nameof(ItemAddedPayload))]
[JsonDerivedType(typeof(ItemRemovedPayload), typeDiscriminator: nameof(ItemRemovedPayload))]
[JsonDerivedType(typeof(OrderCreatedPayload), typeDiscriminator: nameof(OrderCreatedPayload))]
[JsonDerivedType(typeof(StateChangedPayload), typeDiscriminator: nameof(StateChangedPayload))]
[JsonDerivedType(typeof(StateChangedInProcessPayload), typeDiscriminator: nameof(StateChangedInProcessPayload))]
public abstract record OrderHistoryItemPayload();