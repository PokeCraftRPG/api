using Bogus;
using PokeGame.Core;
using PokeGame.Core.Forms;
using PokeGame.Core.Species;
using PokeGame.Core.Varieties;
using PokeGame.Core.Worlds;

namespace PokeGame.Builders;

public class FormBuilder
{
  private readonly Faker _faker = new();

  private WorldId? _worldId;
  private Guid? _id;
  private SpeciesId? _speciesId;
  private Variety? _variety;
  private FormCategory? _category;
  private string? _key;
  private FormTypes? _types;
  private FormAbilities? _abilities;
  private BaseStatistics? _baseStatistics;
  private FormYield? _yield;
  private FormSize? _size;
  private DateTime? _createdOn;
  private UserId? _userId;
  private bool _nameSet;
  private string? _name;
  private bool _descriptionSet;
  private string? _description;
  private bool _spritesSet;
  private FormSprites? _sprites;

  public FormBuilder WithWorldId(WorldId worldId)
  {
    _worldId = worldId;
    return this;
  }

  public FormBuilder WithWorld(World world)
  {
    _worldId = world.Id;
    return this;
  }

  public FormBuilder WithId(Guid id)
  {
    _id = id;
    return this;
  }

  public FormBuilder WithSpecies(PokemonSpecies species)
  {
    _speciesId = species.Id;
    _worldId ??= species.WorldId;
    return this;
  }

  public FormBuilder WithSpeciesId(SpeciesId speciesId)
  {
    _speciesId = speciesId;
    _worldId ??= speciesId.WorldId;
    return this;
  }

  public FormBuilder WithVariety(Variety variety)
  {
    _variety = variety;
    _speciesId = variety.SpeciesId;
    _worldId ??= variety.WorldId;
    return this;
  }

  public FormBuilder WithCategory(FormCategory category)
  {
    _category = category;
    return this;
  }

  public FormBuilder WithKey(string key)
  {
    _key = key;
    return this;
  }

  public FormBuilder WithTypes(FormTypes types)
  {
    _types = types;
    return this;
  }

  public FormBuilder WithAbilities(FormAbilities abilities)
  {
    _abilities = abilities;
    return this;
  }

  public FormBuilder WithBaseStatistics(BaseStatistics baseStatistics)
  {
    _baseStatistics = baseStatistics;
    return this;
  }

  public FormBuilder WithYield(FormYield yield)
  {
    _yield = yield;
    return this;
  }

  public FormBuilder WithSize(FormSize size)
  {
    _size = size;
    return this;
  }

  public FormBuilder WithSprites(FormSprites? sprites)
  {
    _sprites = sprites;
    _spritesSet = true;
    return this;
  }

  public FormBuilder WithCreatedOn(DateTime createdOn)
  {
    _createdOn = createdOn;
    return this;
  }

  public FormBuilder WithUserId(UserId userId)
  {
    _userId = userId;
    return this;
  }

  public FormBuilder WithName(string? name)
  {
    _name = name;
    _nameSet = true;
    return this;
  }

  public FormBuilder WithDescription(string? description)
  {
    _description = description;
    _descriptionSet = true;
    return this;
  }

  public Form Build()
  {
    WorldId worldId = _worldId ?? _variety?.WorldId ?? _speciesId?.WorldId ?? WorldId.NewId();
    SpeciesId speciesId = _speciesId ?? new SpeciesBuilder().WithWorldId(worldId).Build().Id;
    Variety variety = _variety ?? new VarietyBuilder().WithSpeciesId(speciesId).Build();
    FormId formId = new(worldId, _id ?? Guid.NewGuid());
    Key key = new(_key ?? _faker.Internet.DomainWord());
    FormTypes types = _types ?? new FormTypes();
    FormAbilities abilities = _abilities ?? new FormAbilities(new AbilityBuilder().WithWorldId(worldId).Build().Id);
    BaseStatistics baseStatistics = _baseStatistics ?? new BaseStatistics(1, 1, 1, 1, 1, 1);
    FormYield yield = _yield ?? new FormYield(1, 1, 0, 0, 0, 0, 0);
    FormSize size = _size ?? new FormSize(1, 1);
    Form form = new(
      formId,
      variety,
      _category ?? FormCategory.Default,
      key,
      types,
      abilities,
      baseStatistics,
      yield,
      size,
      _createdOn,
      _userId);
    if (_nameSet)
    {
      form.Rename(Name.TryCreate(_name));
    }
    if (_descriptionSet)
    {
      form.Describe(Description.TryCreate(_description));
    }
    if (_spritesSet)
    {
      form.SetSprites(_sprites);
    }

    return form;
  }
}
