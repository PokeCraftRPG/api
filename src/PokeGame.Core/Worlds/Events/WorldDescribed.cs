namespace PokeGame.Core.Worlds.Events;

public sealed record WorldDescribed(Description? Description) : DomainEvent;
