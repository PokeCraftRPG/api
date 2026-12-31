namespace PokeGame.Core.Worlds.Events;

public sealed record WorldUpdated(Optional<DisplayName>? DisplayName, Optional<Description>? Description) : DomainEvent
{
  [JsonIgnore]
  public bool HasChanges => DisplayName is not null || Description is not null;
}
