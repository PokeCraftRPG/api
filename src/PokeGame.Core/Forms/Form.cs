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
  public FormCategory Category { get; private set; }

  private Key? _key;
  public Key Key => _key ?? throw new InvalidOperationException("The form has not been initialized.");
  public Name? Name { get; private set; }
  public Description? Description { get; private set; }

  private FormTypes? _types;
  public FormTypes Types => _types ?? throw new InvalidOperationException("The form has not been initialized.");
  private FormAbilities? _abilities;
  public FormAbilities Abilities => _abilities ?? throw new InvalidOperationException("The form has not been initialized.");
  private BaseStatistics? _baseStatistics;
  public BaseStatistics BaseStatistics => _baseStatistics ?? throw new InvalidOperationException("The form has not been initialized.");
  private FormYield? _yield;
  public FormYield Yield => _yield ?? throw new InvalidOperationException("The form has not been initialized.");
  private FormSize? _size;
  public FormSize Size => _size ?? throw new InvalidOperationException("The form has not been initialized.");

  public FormSprites? Sprites { get; private set; }

  public Form() : base()
  {
  }

  public Form(
    FormId formId,
    Variety variety,
    FormCategory category,
    Key key,
    FormTypes types,
    FormAbilities abilities,
    BaseStatistics baseStatistics,
    FormYield yield,
    FormSize size,
    DateTime? createdOn = null,
    UserId? userId = null) : base(formId.StreamId)
  {
    WorldMismatchException.ThrowIfMismatch(this, variety);

    if (!Enum.IsDefined(category))
    {
      throw new ArgumentOutOfRangeException(nameof(category));
    }

    EnsureSameWorld(abilities);

    Raise(new FormCreated(variety.SpeciesId, variety.Id, category, key, types, abilities, baseStatistics, yield, size), createdOn, userId);
  }
  private void Handle(FormCreated @event)
  {
    _speciesId = @event.SpeciesId;
    _varietyId = @event.VarietyId;
    Category = @event.Category;

    _key = @event.Key;

    _types = @event.Types;
    _abilities = @event.Abilities;
    _baseStatistics = @event.BaseStatistics;
    _yield = @event.Yield;
    _size = @event.Size;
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

  public void SetAbilities(FormAbilities abilities, DateTime? changedOn = null, UserId? userId = null)
  {
    EnsureSameWorld(abilities);

    if (!Equals(Abilities, abilities))
    {
      Raise(new FormAbilitiesChanged(abilities), changedOn, userId);
    }
  }
  private void Handle(FormAbilitiesChanged @event)
  {
    _abilities = @event.Abilities;
  }

  public void SetBaseStatistics(BaseStatistics baseStatistics, DateTime? changedOn = null, UserId? userId = null)
  {
    if (!Equals(BaseStatistics, baseStatistics))
    {
      Raise(new FormBaseStatisticsChanged(baseStatistics), changedOn, userId);
    }
  }
  private void Handle(FormBaseStatisticsChanged @event)
  {
    _baseStatistics = @event.BaseStatistics;
  }

  public void SetCategory(FormCategory category, DateTime? changedOn = null, UserId? userId = null)
  {
    if (!Enum.IsDefined(category))
    {
      throw new ArgumentOutOfRangeException(nameof(category));
    }

    if (Category != category)
    {
      if (Category is not (FormCategory.Default or FormCategory.Alternative) || category is not (FormCategory.Default or FormCategory.Alternative))
      {
        throw new InvalidFormCategoryTransitionException(this, category);
      }

      Raise(new FormCategoryChanged(category), changedOn, userId);
    }
  }
  private void Handle(FormCategoryChanged @event)
  {
    Category = @event.Category;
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

  public void SetSprites(FormSprites? sprites, DateTime? changedOn = null, UserId? userId = null)
  {
    if (!Equals(Sprites, sprites))
    {
      Raise(new FormSpritesChanged(sprites), changedOn, userId);
    }
  }
  private void Handle(FormSpritesChanged @event)
  {
    Sprites = @event.Sprites;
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
    _types = @event.Types;
  }

  public void SetYield(FormYield yield, DateTime? changedOn = null, UserId? userId = null)
  {
    if (!Equals(Yield, yield))
    {
      Raise(new FormYieldChanged(yield), changedOn, userId);
    }
  }
  private void Handle(FormYieldChanged @event)
  {
    _yield = @event.Yield;
  }

  private void EnsureSameWorld(FormAbilities abilities)
  {
    WorldMismatchException.ThrowIfMismatch(this, abilities.PrimaryId);
    if (abilities.SecondaryId is not null)
    {
      WorldMismatchException.ThrowIfMismatch(this, abilities.SecondaryId);
    }
    if (abilities.HiddenId is not null)
    {
      WorldMismatchException.ThrowIfMismatch(this, abilities.HiddenId);
    }
  }

  public override string ToString() => $"{Name?.Value ?? Key.Value} | {base.ToString()}";
}
