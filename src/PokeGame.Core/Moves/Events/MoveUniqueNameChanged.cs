namespace PokeGame.Core.Moves.Events;

public sealed record MoveUniqueNameChanged(UniqueName UniqueName) : DomainEvent;
