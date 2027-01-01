namespace PokeGame.Core.Items.Events;

public sealed record ItemRenamed(Name? Name) : DomainEvent;
