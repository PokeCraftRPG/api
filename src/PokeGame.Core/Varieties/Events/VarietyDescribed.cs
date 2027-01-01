namespace PokeGame.Core.Varieties.Events;

public sealed record VarietyDescribed(Description? Description) : DomainEvent;
