namespace PokeGame.Core.Moves.Events;

public sealed record MoveDescribed(Description? Description) : DomainEvent;
