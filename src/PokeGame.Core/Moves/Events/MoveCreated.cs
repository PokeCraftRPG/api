namespace PokeGame.Core.Moves.Events;

public sealed record MoveCreated(PokemonType Type, MoveCategory Category, UniqueName UniqueName) : DomainEvent;
