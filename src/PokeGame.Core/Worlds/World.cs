using PokeGame.Core.Worlds.Events;

namespace PokeGame.Core.Worlds;

public sealed class World : AggregateRoot, IEntityProvider
{
  public const string EntityType = "World";

  public new WorldId Id => new(base.Id);
  public Guid EntityId => Id.ToGuid();

  private UserId? _ownerId = null;
  public UserId OwnerId => _ownerId ?? throw new InvalidOperationException("The world has not been initialized.");

  private Key? _key = null;
  public Key Key => _key ?? throw new InvalidOperationException("The world has not been initialized.");
  public Name? Name { get; private set; }
  public Description? Description { get; private set; }

  public World() : base()
  {
  }

  public World(WorldId worldId, UserId ownerId, Key key, DateTime? createdOn = null)
    : base(worldId.StreamId)
  {
    Raise(new WorldCreated(ownerId, key), createdOn, ownerId);
  }
  private void Handle(WorldCreated @event)
  {
    _ownerId = @event.OwnerId;

    _key = @event.Key;
  }

  public void Delete(DateTime? deletedOn = null, UserId? userId = null)
  {
    if (!IsDeleted)
    {
      Raise(new WorldDeleted(), deletedOn, userId);
    }
  }

  public void Describe(Description? description, DateTime? describedOn = null, UserId? userId = null)
  {
    if (!Equals(Description, description))
    {
      Raise(new WorldDescribed(description), describedOn, userId);
    }
  }
  private void Handle(WorldDescribed @event)
  {
    Description = @event.Description;
  }

  public EntityKey GetEntityKey() => new(EntityType, EntityId);

  public void Rename(Name? name, DateTime? renamedOn = null, UserId? userId = null)
  {
    if (!Equals(Name, name))
    {
      Raise(new WorldRenamed(name), renamedOn, userId);
    }
  }
  private void Handle(WorldRenamed @event)
  {
    Name = @event.Name;
  }

  public void SetKey(Key key, DateTime? changedOn = null, UserId? userId = null)
  {
    if (!Equals(Key, key))
    {
      Raise(new WorldKeyChanged(key), changedOn, userId);
    }
  }
  private void Handle(WorldKeyChanged @event)
  {
    _key = @event.Key;
  }

  public override string ToString() => $"{Name?.Value ?? Key.Value}";
}
