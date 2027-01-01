using Bogus;
using PokeGame.Core;
using PokeGame.Core.Varieties;
using PokeGame.Core.Worlds;

namespace PokeGame.Builders;

public class VarietyBuilder
{
  private readonly Faker _faker = new();

  private WorldId? _worldId;
  private Guid? _id;
  private string? _key;
  private DateTime? _createdOn;
  private UserId? _userId;
  private bool _nameSet;
  private string? _name;
  private bool _descriptionSet;
  private string? _description;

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

  public Variety Build()
  {
    WorldId worldId = _worldId ?? WorldId.NewId();
    VarietyId varietyId = new(worldId, _id ?? Guid.NewGuid());
    Key key = new(_key ?? _faker.Internet.DomainWord());
    Variety variety = new(varietyId, key, _createdOn, _userId);
    if (_nameSet)
    {
      variety.Rename(Name.TryCreate(_name));
    }
    if (_descriptionSet)
    {
      variety.Describe(Description.TryCreate(_description));
    }

    return variety;
  }
}
