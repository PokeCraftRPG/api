namespace PokeGame.Core.Worlds.Events;

public sealed record WorldCreated(UserId OwnerId, Key Key) : DomainEvent;
