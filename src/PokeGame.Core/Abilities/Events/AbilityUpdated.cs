namespace PokeGame.Core.Abilities.Events;

public sealed record AbilityUpdated(Optional<Name>? Name, Optional<Description>? Description) : DomainEvent
{
  [JsonIgnore]
  public bool HasChanges => Name is not null || Description is not null;
}
