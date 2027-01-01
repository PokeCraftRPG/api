namespace PokeGame.Core.Forms.Events;

public sealed record FormDefaultChanged(bool IsDefault) : DomainEvent;
