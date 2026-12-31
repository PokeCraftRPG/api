namespace PokeGame.Core.Moves.Events;

public sealed record MoveUpdated(
  Optional<DisplayName>? DisplayName,
  Optional<Description>? Description,
  Optional<Accuracy>? Accuracy,
  Optional<Power>? Power,
  Optional<PowerPoints>? PowerPoints) : DomainEvent
{
  [JsonIgnore]
  public bool HasChanges => DisplayName is not null || Description is not null
    || Accuracy is not null || Power is not null || PowerPoints is not null;
}
