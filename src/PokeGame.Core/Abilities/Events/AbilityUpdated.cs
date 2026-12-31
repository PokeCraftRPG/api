namespace PokeGame.Core.Abilities.Events;

public sealed record AbilityUpdated(Optional<DisplayName>? DisplayName, Optional<Description>? Description) : DomainEvent
{
  [JsonIgnore]
  public bool HasChanges => DisplayName is not null || Description is not null;
}
