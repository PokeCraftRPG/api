namespace PokeGame.Core.Worlds.Events;

public sealed record WorldRenamed(Name? Name) : DomainEvent;
