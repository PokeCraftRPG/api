namespace PokeGame.Core.Moves.Events;

public sealed record MoveUpdated(Optional<DisplayName>? DisplayName, Optional<Description>? Description) : DomainEvent
{
  [JsonIgnore]
  public bool HasChanges => DisplayName is not null || Description is not null;
}
