using Bogus;
using PokeGame.Core;
using PokeGame.Core.Species;
using PokeGame.Core.Varieties;
using PokeGame.Core.Worlds;

namespace PokeGame.Builders;

public class VarietyBuilder
{
  private readonly Faker _faker = new();

  private WorldId? _worldId;
  private Guid? _id;
  private SpeciesId? _speciesId;
  private string? _key;
  private DateTime? _createdOn;
  private UserId? _userId;
  private bool _nameSet;
  private string? _name;
  private bool _descriptionSet;
  private string? _description;
  private bool _isDefaultSet;
  private bool _isDefault;
  private bool _traitsSet;
  private bool _canChangeForm;
  private byte? _genderRatio;
  private string? _genus;

  public VarietyBuilder WithWorldId(WorldId worldId)
  {
    _worldId = worldId;
    return this;
  }

  public VarietyBuilder WithWorld(World world)
  {
    _worldId = world.Id;
    return this;
  }

  public VarietyBuilder WithId(Guid id)
  {
    _id = id;
    return this;
  }

  public VarietyBuilder WithSpecies(PokemonSpecies species)
  {
    _speciesId = species.Id;
    _worldId ??= species.WorldId;
    return this;
  }

  public VarietyBuilder WithSpeciesId(SpeciesId speciesId)
  {
    _speciesId = speciesId;
    _worldId ??= speciesId.WorldId;
    return this;
  }

  public VarietyBuilder WithKey(string key)
  {
    _key = key;
    return this;
  }

  public VarietyBuilder WithCreatedOn(DateTime createdOn)
  {
    _createdOn = createdOn;
    return this;
  }

  public VarietyBuilder WithUserId(UserId userId)
  {
    _userId = userId;
    return this;
  }

  public VarietyBuilder WithName(string? name)
  {
    _name = name;
    _nameSet = true;
    return this;
  }

  public VarietyBuilder WithDescription(string? description)
  {
    _description = description;
    _descriptionSet = true;
    return this;
  }

  public VarietyBuilder WithIsDefault(bool isDefault = true)
  {
    _isDefault = isDefault;
    _isDefaultSet = true;
    return this;
  }

  public VarietyBuilder WithTraits(bool canChangeForm, byte? genderRatio, string? genus)
  {
    _canChangeForm = canChangeForm;
    _genderRatio = genderRatio;
    _genus = genus;
    _traitsSet = true;
    return this;
  }

  public Variety Build()
  {
    WorldId worldId = _worldId ?? _speciesId?.WorldId ?? WorldId.NewId();
    SpeciesId speciesId = _speciesId ?? new SpeciesBuilder().WithWorldId(worldId).Build().Id;
    VarietyId varietyId = new(worldId, _id ?? Guid.NewGuid());
    Key key = new(_key ?? _faker.Internet.DomainWord());
    Variety variety = new(varietyId, speciesId, key, _createdOn, _userId);
    if (_nameSet)
    {
      variety.Rename(Name.TryCreate(_name));
    }
    if (_descriptionSet)
    {
      variety.Describe(Description.TryCreate(_description));
    }
    if (_isDefaultSet)
    {
      variety.SetDefault(_isDefault);
    }
    if (_traitsSet)
    {
      variety.SetTraits(
        _canChangeForm,
        _genderRatio is null ? null : new GenderRatio(_genderRatio.Value),
        Genus.TryCreate(_genus));
    }

    return variety;
  }
}
