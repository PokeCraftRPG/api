namespace PokeGame.Core.Worlds.Events;

public sealed record WorldUniqueNameChanged(UniqueName UniqueName) : DomainEvent;
