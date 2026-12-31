using PokeGame.Core.Regions.Events;
using PokeGame.Core.Worlds;

namespace PokeGame.Core.Regions;

public sealed class Region : AggregateRoot, IEntityProvider
{
  public const string EntityType = "Region";

  public new RegionId Id => new(base.Id);
  public WorldId WorldId => Id.WorldId;
  public Guid EntityId => Id.EntityId;

  private UniqueName? _uniqueName = null;
  public UniqueName UniqueName => _uniqueName ?? throw new InvalidOperationException("The region has not been initialized.");
  public DisplayName? DisplayName { get; private set; }
  public Description? Description { get; private set; }

  public Region() : base()
  {
  }

  public Region(RegionId regionId, UniqueName uniqueName, DateTime? createdOn = null, UserId? userId = null)
    : base(regionId.StreamId)
  {
    Raise(new RegionCreated(uniqueName), createdOn, userId);
  }
  private void Handle(RegionCreated @event)
  {
    _uniqueName = @event.UniqueName;
  }

  public void Delete(DateTime? deletedOn = null, UserId? userId = null)
  {
    if (!IsDeleted)
    {
      Raise(new RegionDeleted(), deletedOn, userId);
    }
  }

  public EntityKey GetEntityKey() => new(EntityType, EntityId, WorldId);

  public void SetUniqueName(UniqueName uniqueName, DateTime? changedOn = null, UserId? userId = null)
  {
    if (!Equals(UniqueName, uniqueName))
    {
      Raise(new RegionUniqueNameChanged(uniqueName), changedOn, userId);
    }
  }
  private void Handle(RegionUniqueNameChanged @event)
  {
    _uniqueName = @event.UniqueName;
  }

  public void Update(Optional<DisplayName>? displayName = null, Optional<Description>? description = null, DateTime? updatedOn = null, UserId? userId = null)
  {
    RegionUpdated @event = new(
      displayName is null || Equals(displayName.Value, DisplayName) ? null : displayName,
      description is null || Equals(description.Value, Description) ? null : description);

    if (@event.HasChanges)
    {
      Raise(@event, updatedOn, userId);
    }
  }
  private void Handle(RegionUpdated @event)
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

  public override string ToString() => $"{DisplayName?.Value ?? UniqueName.Value} | {base.ToString()}";
}
