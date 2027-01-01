namespace PokeGame.Core.Items.Events;

public sealed record ItemDescribed(Description? Description) : DomainEvent;
