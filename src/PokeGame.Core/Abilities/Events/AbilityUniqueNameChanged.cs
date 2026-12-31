namespace PokeGame.Core.Abilities.Events;

public sealed record AbilityUniqueNameChanged(UniqueName UniqueName) : DomainEvent;
