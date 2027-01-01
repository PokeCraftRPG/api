namespace PokeGame.Core.Forms.Events;

public sealed record FormRenamed(Name? Name) : DomainEvent;
