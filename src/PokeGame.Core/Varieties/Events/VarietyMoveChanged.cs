namespace PokeGame.Core.Varieties.Events;

public sealed record VarietyMoveChanged(Guid Id, VarietyMove Move) : DomainEvent;
