using PokeGame.Core.Moves.Events;
using PokeGame.Core.Worlds;

namespace PokeGame.Core.Moves;

public sealed class Move : AggregateRoot, IEntityProvider
{
  public const string EntityType = "Move";

  public new MoveId Id => new(base.Id);
  public WorldId WorldId => Id.WorldId;
  public Guid EntityId => Id.EntityId;

  public PokemonType Type { get; private set; }
  public MoveCategory Category { get; private set; }

  private UniqueName? _uniqueName = null;
  public UniqueName UniqueName => _uniqueName ?? throw new InvalidOperationException("The move has not been initialized.");
  public DisplayName? DisplayName { get; private set; }
  public Description? Description { get; private set; }

  public Accuracy? Accuracy { get; private set; }
  public Power? Power { get; private set; }
  public PowerPoints? PowerPoints { get; private set; }

  public Move() : base()
  {
  }

  public Move(MoveId moveId, PokemonType type, MoveCategory category, UniqueName uniqueName, DateTime? createdOn = null, UserId? userId = null)
    : base(moveId.StreamId)
  {
    if (!Enum.IsDefined(type))
    {
      throw new ArgumentOutOfRangeException(nameof(type));
    }
    if (!Enum.IsDefined(category))
    {
      throw new ArgumentOutOfRangeException(nameof(category));
    }

    Raise(new MoveCreated(type, category, uniqueName), createdOn, userId);
  }
  private void Handle(MoveCreated @event)
  {
    Type = @event.Type;
    Category = @event.Category;

    _uniqueName = @event.UniqueName;
  }

  public void Delete(DateTime? deletedOn = null, UserId? userId = null)
  {
    if (!IsDeleted)
    {
      Raise(new MoveDeleted(), deletedOn, userId);
    }
  }

  public EntityKey GetEntityKey() => new(EntityType, EntityId, WorldId);

  public void SetUniqueName(UniqueName uniqueName, DateTime? changedOn = null, UserId? userId = null)
  {
    if (!Equals(UniqueName, uniqueName))
    {
      Raise(new MoveUniqueNameChanged(uniqueName), changedOn, userId);
    }
  }
  private void Handle(MoveUniqueNameChanged @event)
  {
    _uniqueName = @event.UniqueName;
  }

  public void Update(
    Optional<DisplayName>? displayName = null,
    Optional<Description>? description = null,
    Optional<Accuracy>? accuracy = null,
    Optional<Power>? power = null,
    Optional<PowerPoints>? powerPoints = null,
    DateTime? updatedOn = null,
    UserId? userId = null)
  {
    MoveUpdated @event = new(
      displayName is null || Equals(displayName.Value, DisplayName) ? null : displayName,
      description is null || Equals(description.Value, Description) ? null : description,
      accuracy is null || Equals(accuracy.Value, Accuracy) ? null : accuracy,
      power is null || Equals(power.Value, Power) ? null : power,
      powerPoints is null || Equals(powerPoints.Value, PowerPoints) ? null : powerPoints);

    if (@event.HasChanges)
    {
      Raise(@event, updatedOn, userId);
    }
  }
  private void Handle(MoveUpdated @event)
  {
    if (@event.DisplayName is not null)
    {
      DisplayName = @event.DisplayName.Value;
    }
    if (@event.Description is not null)
    {
      Description = @event.Description.Value;
    }

    if (@event.Accuracy is not null)
    {
      Accuracy = @event.Accuracy.Value;
    }
    if (@event.Power is not null)
    {
      Power = @event.Power.Value;
    }
    if (@event.PowerPoints is not null)
    {
      PowerPoints = @event.PowerPoints.Value;
    }
  }

  public override string ToString() => $"{DisplayName?.Value ?? UniqueName.Value} | {base.ToString()}";
}
