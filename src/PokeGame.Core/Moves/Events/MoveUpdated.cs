namespace PokeGame.Core.Moves.Events;

public sealed record MoveUpdated(Optional<Name>? Name, Optional<Description>? Description) : DomainEvent
{
  [JsonIgnore]
  public bool HasChanges => Name is not null || Description is not null;
}
