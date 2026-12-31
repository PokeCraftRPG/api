namespace PokeGame.Core;

public abstract record DomainEvent
{
  public long Version { get; set; }
  public DateTime OccurredOn { get; set; }
  public UserId? UserId { get; set; }
}
