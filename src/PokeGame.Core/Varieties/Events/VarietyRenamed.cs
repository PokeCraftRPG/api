namespace PokeGame.Core.Varieties.Events;

public sealed record VarietyRenamed(Name? Name) : DomainEvent;
