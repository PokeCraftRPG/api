namespace PokeGame.Core.Abilities.Events;

public sealed record AbilityDescribed(Description? Description) : DomainEvent;
