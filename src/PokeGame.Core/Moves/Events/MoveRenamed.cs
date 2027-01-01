namespace PokeGame.Core.Moves.Events;

public sealed record MoveRenamed(Name? Name) : DomainEvent;
