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
  public FormCategory Category { get; private set; } // TODO(fpion): can we change the category? At least between Default and Alternative?

  private Key? _key;
  public Key Key => _key ?? throw new InvalidOperationException("The form has not been initialized.");
  public Name? Name { get; private set; }
  public Description? Description { get; private set; }

  public FormTypes Types { get; private set; } = new(); // TODO(fpion): Mandatory or optional?
  // TODO(fpion): Abilities; Mandatory or optional?
  // TODO(fpion): BaseStatistics; Mandatory or optional?
  // TODO(fpion): Yield; Mandatory or optional?
  private FormSize? _size;
  public FormSize Size => _size ?? throw new InvalidOperationException("The form has not been initialized."); // TODO(fpion): Mandatory or optional?
  private FormSprites? _sprites;
  public FormSprites Sprites => _sprites ?? throw new InvalidOperationException("The form has not been initialized."); // TODO(fpion): Mandatory or optional?

  public Form() : base()
  {
  }

  public Form(
    FormId formId,
    Variety variety,
    FormCategory category,
    Key key,
    FormTypes types,
    FormSize size,
    FormSprites sprites,
    DateTime? createdOn = null,
    UserId? userId = null) : base(formId.StreamId)
  {
    WorldMismatchException.ThrowIfMismatch(this, variety);

    if (!Enum.IsDefined(category))
    {
      throw new ArgumentOutOfRangeException(nameof(category));
    }

    Raise(new FormCreated(variety.SpeciesId, variety.Id, category, key, types, size, sprites), createdOn, userId);
  }
  private void Handle(FormCreated @event)
  {
    _speciesId = @event.SpeciesId;
    _varietyId = @event.VarietyId;
    Category = @event.Category;

    _key = @event.Key;

    Types = @event.Types;
    _size = @event.Size;
    _sprites = @event.Sprites;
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

  public void SetSize(FormSize size, DateTime? changedOn = null, UserId? userId = null)
  {
    if (!Equals(Size, size))
    {
      Raise(new FormSizeChanged(size), changedOn, userId);
    }
  }
  private void Handle(FormSizeChanged @event)
  {
    _size = @event.Size;
  }

  public void SetSize(FormSprites sprites, DateTime? changedOn = null, UserId? userId = null)
  {
    if (!Equals(Sprites, sprites))
    {
      Raise(new FormSpritesChanged(sprites), changedOn, userId);
    }
  }
  private void Handle(FormSpritesChanged @event)
  {
    _sprites = @event.Sprites;
  }

  public void SetTypes(FormTypes types, DateTime? changedOn = null, UserId? userId = null)
  {
    if (!Equals(Types, types))
    {
      Raise(new FormTypesChanged(types), changedOn, userId);
    }
  }
  private void Handle(FormTypesChanged @event)
  {
    Types = @event.Types;
  }

  public override string ToString() => $"{Name?.Value ?? Key.Value} | {base.ToString()}";
}
