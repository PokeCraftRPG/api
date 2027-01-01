using PokeGame.Core.Regions.Events;
using PokeGame.Core.Worlds;

namespace PokeGame.Core.Regions;

public sealed class Region : AggregateRoot, IEntityProvider
{
  public const string EntityType = "Region";

  public new RegionId Id => new(base.Id);
  public WorldId WorldId => Id.WorldId;
  public Guid EntityId => Id.EntityId;

  private Key? _key = null;
  public Key Key => _key ?? throw new InvalidOperationException("The region has not been initialized.");
  public Name? Name { get; private set; }
  public Description? Description { get; private set; }

  public Region() : base()
  {
  }

  public Region(RegionId regionId, Key key, DateTime? createdOn = null, UserId? userId = null)
    : base(regionId.StreamId)
  {
    Raise(new RegionCreated(key), createdOn, userId);
  }
  private void Handle(RegionCreated @event)
  {
    _key = @event.Key;
  }

  public void Delete(DateTime? deletedOn = null, UserId? userId = null)
  {
    if (!IsDeleted)
    {
      Raise(new RegionDeleted(), deletedOn, userId);
    }
  }

  public void Describe(Description? description, DateTime? describedOn = null, UserId? userId = null)
  {
    if (!Equals(Description, description))
    {
      Raise(new RegionDescribed(description), describedOn, userId);
    }
  }
  private void Handle(RegionDescribed @event)
  {
    Description = @event.Description;
  }

  public EntityKey GetEntityKey() => new(EntityType, EntityId, WorldId);

  public void Rename(Name? name, DateTime? renamedOn = null, UserId? userId = null)
  {
    if (!Equals(Name, name))
    {
      Raise(new RegionRenamed(name), renamedOn, userId);
    }
  }
  private void Handle(RegionRenamed @event)
  {
    Name = @event.Name;
  }

  public void SetKey(Key key, DateTime? changedOn = null, UserId? userId = null)
  {
    if (!Equals(Key, key))
    {
      Raise(new RegionKeyChanged(key), changedOn, userId);
    }
  }
  private void Handle(RegionKeyChanged @event)
  {
    _key = @event.Key;
  }

  public override string ToString() => $"{Name?.Value ?? Key.Value} | {base.ToString()}";
}
