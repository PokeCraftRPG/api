namespace PokeGame.Core.Worlds.Events;

public sealed record WorldUpdated(Optional<Name>? Name, Optional<Description>? Description) : DomainEvent
{
  [JsonIgnore]
  public bool HasChanges => Name is not null || Description is not null;
}
