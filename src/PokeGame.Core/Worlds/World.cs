using PokeGame.Core.Worlds.Events;

namespace PokeGame.Core.Worlds;

public sealed class World : AggregateRoot, IEntityProvider
{
  public const string EntityType = "World";

  public new WorldId Id => new(base.Id);
  public Guid EntityId => Id.ToGuid();

  private UserId? _ownerId = null;
  public UserId OwnerId => _ownerId ?? throw new InvalidOperationException("The world has not been initialized.");

  private UniqueName? _uniqueName = null;
  public UniqueName UniqueName => _uniqueName ?? throw new InvalidOperationException("The world has not been initialized.");
  public DisplayName? DisplayName { get; private set; }
  public Description? Description { get; private set; }

  public World() : base()
  {
  }

  public World(WorldId worldId, UserId ownerId, UniqueName uniqueName, DateTime? createdOn = null)
    : base(worldId.StreamId)
  {
    Raise(new WorldCreated(ownerId, uniqueName), createdOn, ownerId);
  }
  private void Handle(WorldCreated @event)
  {
    _ownerId = @event.OwnerId;

    _uniqueName = @event.UniqueName;
  }

  public void Delete(DateTime? deletedOn = null, UserId? userId = null)
  {
    if (!IsDeleted)
    {
      Raise(new WorldDeleted(), deletedOn, userId);
    }
  }

  public EntityKey GetEntityKey() => new(EntityType, EntityId);

  public void SetUniqueName(UniqueName uniqueName, DateTime? changedOn = null, UserId? userId = null)
  {
    if (!Equals(UniqueName, uniqueName))
    {
      Raise(new WorldUniqueNameChanged(uniqueName), changedOn, userId);
    }
  }
  private void Handle(WorldUniqueNameChanged @event)
  {
    _uniqueName = @event.UniqueName;
  }

  public void Update(Optional<DisplayName>? displayName = null, Optional<Description>? description = null, DateTime? updatedOn = null, UserId? userId = null)
  {
    WorldUpdated @event = new(
      displayName is null || !Equals(displayName.Value, DisplayName) ? displayName : null,
      description is null || !Equals(description.Value, Description) ? description : null);

    if (@event.HasChanges)
    {
      Raise(@event, updatedOn, userId);
    }
  }
  private void Handle(WorldUpdated @event)
  {
    if (@event.DisplayName is not null)
    {
      DisplayName = @event.DisplayName.Value;
    }
    if (@event.Description is not null)
    {
      Description = @event.Description.Value;
    }
  }

  public override string ToString() => $"{DisplayName?.Value ?? UniqueName.Value}";
}
