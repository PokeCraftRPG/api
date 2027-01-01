namespace PokeGame.Core.Abilities.Events;

public sealed record AbilityRenamed(Name? Name) : DomainEvent;
