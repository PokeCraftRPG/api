namespace PokeGame.Core.Abilities.Events;

public sealed record AbilityCreated(UniqueName UniqueName) : DomainEvent;
