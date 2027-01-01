namespace PokeGame.Core.Varieties.Events;

public sealed record VarietyDefaultChanged(bool IsDefault) : DomainEvent;
