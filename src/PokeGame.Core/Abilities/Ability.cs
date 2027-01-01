using PokeGame.Core.Abilities.Events;
using PokeGame.Core.Worlds;

namespace PokeGame.Core.Abilities;

public sealed class Ability : AggregateRoot, IEntityProvider
{
  public const string EntityType = "Ability";

  public new AbilityId Id => new(base.Id);
  public WorldId WorldId => Id.WorldId;
  public Guid EntityId => Id.EntityId;

  private Key? _key = null;
  public Key Key => _key ?? throw new InvalidOperationException("The ability has not been initialized.");
  public Name? Name { get; private set; }
  public Description? Description { get; private set; }

  public Ability() : base()
  {
  }

  public Ability(AbilityId abilityId, Key key, DateTime? createdOn = null, UserId? userId = null)
    : base(abilityId.StreamId)
  {
    Raise(new AbilityCreated(key), createdOn, userId);
  }
  private void Handle(AbilityCreated @event)
  {
    _key = @event.Key;
  }

  public void Delete(DateTime? deletedOn = null, UserId? userId = null)
  {
    if (!IsDeleted)
    {
      Raise(new AbilityDeleted(), deletedOn, userId);
    }
  }

  public EntityKey GetEntityKey() => new(EntityType, EntityId, WorldId);

  public void SetKey(Key key, DateTime? changedOn = null, UserId? userId = null)
  {
    if (!Equals(Key, key))
    {
      Raise(new AbilityKeyChanged(key), changedOn, userId);
    }
  }
  private void Handle(AbilityKeyChanged @event)
  {
    _key = @event.Key;
  }

  public void Update(Optional<Name>? name = null, Optional<Description>? description = null, DateTime? updatedOn = null, UserId? userId = null)
  {
    AbilityUpdated @event = new(
      name is null || Equals(name.Value, Name) ? null : name,
      description is null || Equals(description.Value, Description) ? null : description);

    if (@event.HasChanges)
    {
      Raise(@event, updatedOn, userId);
    }
  }
  private void Handle(AbilityUpdated @event)
  {
    if (@event.Name is not null)
    {
      Name = @event.Name.Value;
    }
    if (@event.Description is not null)
    {
      Description = @event.Description.Value;
    }
  }

  public override string ToString() => $"{Name?.Value ?? Key.Value} | {base.ToString()}";
}
