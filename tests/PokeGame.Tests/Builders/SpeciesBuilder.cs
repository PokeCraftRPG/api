using Bogus;
using PokeGame.Core;
using PokeGame.Core.Species;
using PokeGame.Core.Worlds;

namespace PokeGame.Builders;

public class SpeciesBuilder
{
  private readonly Faker _faker = new();

  private WorldId? _worldId;
  private Guid? _id;
  private int? _number;
  private SpeciesCategory? _category;
  private string? _key;
  private DateTime? _createdOn;
  private UserId? _userId;
  private bool _nameSet;
  private string? _name;
  private bool _descriptionSet;
  private string? _description;
  private bool _breedingSet;
  private SpeciesEggs? _eggs;
  private bool _progressionSet;
  private byte? _baseFriendship;
  private byte? _catchRate;
  private GrowthRate? _growthRate;

  public SpeciesBuilder WithWorldId(WorldId worldId)
  {
    _worldId = worldId;
    return this;
  }

  public SpeciesBuilder WithWorld(World world)
  {
    _worldId = world.Id;
    return this;
  }

  public SpeciesBuilder WithId(Guid id)
  {
    _id = id;
    return this;
  }

  public SpeciesBuilder WithNumber(int number)
  {
    _number = number;
    return this;
  }

  public SpeciesBuilder WithCategory(SpeciesCategory category)
  {
    _category = category;
    return this;
  }

  public SpeciesBuilder WithKey(string key)
  {
    _key = key;
    return this;
  }

  public SpeciesBuilder WithCreatedOn(DateTime createdOn)
  {
    _createdOn = createdOn;
    return this;
  }

  public SpeciesBuilder WithUserId(UserId userId)
  {
    _userId = userId;
    return this;
  }

  public SpeciesBuilder WithName(string? name)
  {
    _name = name;
    _nameSet = true;
    return this;
  }

  public SpeciesBuilder WithDescription(string? description)
  {
    _description = description;
    _descriptionSet = true;
    return this;
  }

  public SpeciesBuilder WithBreeding(SpeciesEggs eggs)
  {
    _eggs = eggs;
    _breedingSet = true;
    return this;
  }

  public SpeciesBuilder WithProgression(byte baseFriendship, byte catchRate, GrowthRate growthRate)
  {
    _baseFriendship = baseFriendship;
    _catchRate = catchRate;
    _growthRate = growthRate;
    _progressionSet = true;
    return this;
  }

  public PokemonSpecies Build()
  {
    WorldId worldId = _worldId ?? WorldId.NewId();
    SpeciesId speciesId = new(worldId, _id ?? Guid.NewGuid());
    Number number = new(_number ?? _faker.Random.Int(Number.MinimumValue, Number.MaximumValue));
    SpeciesCategory category = _category ?? SpeciesCategory.Standard;
    Key key = new(_key ?? _faker.Internet.DomainWord());
    PokemonSpecies species = new(speciesId, number, category, key, createdOn: _createdOn, userId: _userId);
    if (_nameSet)
    {
      species.Rename(Name.TryCreate(_name));
    }
    if (_descriptionSet)
    {
      species.Describe(Description.TryCreate(_description));
    }
    if (_breedingSet)
    {
      species.SetBreeding(_eggs!);
    }
    if (_progressionSet)
    {
      species.SetProgression(
        new Friendship(_baseFriendship!.Value),
        new CatchRate(_catchRate!.Value),
        _growthRate!.Value);
    }

    return species;
  }
}
