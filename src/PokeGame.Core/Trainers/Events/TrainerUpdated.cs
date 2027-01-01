namespace PokeGame.Core.Trainers.Events;

public sealed record TrainerUpdated(Optional<Name>? Name, Optional<Description>? Description) : DomainEvent
{
  [JsonIgnore]
  public bool HasChanges => Name is not null || Description is not null;
}
