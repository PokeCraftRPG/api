namespace PokeGame.Core.Worlds.Events;

public sealed record WorldCreated(UserId OwnerId, UniqueName UniqueName) : DomainEvent;
