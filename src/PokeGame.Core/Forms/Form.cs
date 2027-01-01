using PokeGame.Core.Forms.Events;
using PokeGame.Core.Species;
using PokeGame.Core.Varieties;
using PokeGame.Core.Worlds;

namespace PokeGame.Core.Forms;

public sealed class Form : AggregateRoot, IEntityProvider
{
  public const string EntityType = "Form";

  public new FormId Id => new(base.Id);
  public WorldId WorldId => Id.WorldId;
  public Guid EntityId => Id.EntityId;

  private SpeciesId? _speciesId;
  public SpeciesId SpeciesId => _speciesId ?? throw new InvalidOperationException("The form has not been initialized.");
  private VarietyId? _varietyId;
  public VarietyId VarietyId => _varietyId ?? throw new InvalidOperationException("The form has not been initialized.");
  public bool IsDefault { get; private set; }

  private Key? _key;
  public Key Key => _key ?? throw new InvalidOperationException("The form has not been initialized.");
  public Name? Name { get; private set; }
  public Description? Description { get; private set; }

  // TODO(fpion): Types
  // TODO(fpion): Abilities
  // TODO(fpion): BaseStatistics
  // TODO(fpion): Yield
  // TODO(fpion): Size
  // TODO(fpion): Sprites

  public Form() : base()
  {
  }

  public Form(FormId formId, Variety variety, Key key, DateTime? createdOn = null, UserId? userId = null)
    : base(formId.StreamId)
  {
    WorldMismatchException.ThrowIfMismatch(this, variety);

    Raise(new FormCreated(variety.SpeciesId, variety.Id, key), createdOn, userId);
  }
  private void Handle(FormCreated @event)
  {
    _speciesId = @event.SpeciesId;
    _varietyId = @event.VarietyId;

    _key = @event.Key;
  }

  public void Delete(DateTime? deletedOn = null, UserId? userId = null)
  {
    if (!IsDeleted)
    {
      Raise(new FormDeleted(), deletedOn, userId);
    }
  }

  public void Describe(Description? description, DateTime? describedOn = null, UserId? userId = null)
  {
    if (!Equals(Description, description))
    {
      Raise(new FormDescribed(description), describedOn, userId);
    }
  }
  private void Handle(FormDescribed @event)
  {
    Description = @event.Description;
  }

  public EntityKey GetEntityKey() => new(EntityType, EntityId, WorldId);

  public void Rename(Name? name, DateTime? renamedOn = null, UserId? userId = null)
  {
    if (!Equals(Name, name))
    {
      Raise(new FormRenamed(name), renamedOn, userId);
    }
  }
  private void Handle(FormRenamed @event)
  {
    Name = @event.Name;
  }

  public void SetDefault(bool isDefault = true, DateTime? changedOn = null, UserId? userId = null)
  {
    if (IsDefault != isDefault)
    {
      Raise(new FormDefaultChanged(isDefault), changedOn, userId);
    }
  }
  private void Handle(FormDefaultChanged @event)
  {
    IsDefault = @event.IsDefault;
  }

  public void SetKey(Key key, DateTime? changedOn = null, UserId? userId = null)
  {
    if (!Equals(Key, key))
    {
      Raise(new FormKeyChanged(key), changedOn, userId);
    }
  }
  private void Handle(FormKeyChanged @event)
  {
    _key = @event.Key;
  }

  public override string ToString() => $"{Name?.Value ?? Key.Value} | {base.ToString()}";
}
