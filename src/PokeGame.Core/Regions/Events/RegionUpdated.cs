namespace PokeGame.Core.Regions.Events;

public sealed record RegionUpdated(Optional<Name>? Name, Optional<Description>? Description) : DomainEvent
{
  [JsonIgnore]
  public bool HasChanges => Name is not null || Description is not null;
}
