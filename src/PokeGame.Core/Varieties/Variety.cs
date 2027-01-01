using PokeGame.Core.Varieties.Events;
using PokeGame.Core.Worlds;

namespace PokeGame.Core.Varieties;

public sealed class Variety : AggregateRoot, IEntityProvider
{
  public const string EntityType = "Variety";

  public new VarietyId Id => new(base.Id);
  public WorldId WorldId => Id.WorldId;
  public Guid EntityId => Id.EntityId;

  private Key? _key = null;
  public Key Key => _key ?? throw new InvalidOperationException("The variety has not been initialized.");
  public Name? Name { get; private set; }
  public Description? Description { get; private set; }

  public Variety() : base()
  {
  }

  public Variety(VarietyId varietyId, Key key, DateTime? createdOn = null, UserId? userId = null)
    : base(varietyId.StreamId)
  {
    Raise(new VarietyCreated(key), createdOn, userId);
  }
  private void Handle(VarietyCreated @event)
  {
    _key = @event.Key;
  }

  public void Delete(DateTime? deletedOn = null, UserId? userId = null)
  {
    if (!IsDeleted)
    {
      Raise(new VarietyDeleted(), deletedOn, userId);
    }
  }

  public void Describe(Description? description, DateTime? describedOn = null, UserId? userId = null)
  {
    if (!Equals(Description, description))
    {
      Raise(new VarietyDescribed(description), describedOn, userId);
    }
  }
  private void Handle(VarietyDescribed @event)
  {
    Description = @event.Description;
  }

  public EntityKey GetEntityKey() => new(EntityType, EntityId, WorldId);

  public void Rename(Name? name, DateTime? renamedOn = null, UserId? userId = null)
  {
    if (!Equals(Name, name))
    {
      Raise(new VarietyRenamed(name), renamedOn, userId);
    }
  }
  private void Handle(VarietyRenamed @event)
  {
    Name = @event.Name;
  }

  public void SetKey(Key key, DateTime? changedOn = null, UserId? userId = null)
  {
    if (!Equals(Key, key))
    {
      Raise(new VarietyKeyChanged(key), changedOn, userId);
    }
  }
  private void Handle(VarietyKeyChanged @event)
  {
    _key = @event.Key;
  }

  public override string ToString() => $"{Name?.Value ?? Key.Value} | {base.ToString()}";
}
