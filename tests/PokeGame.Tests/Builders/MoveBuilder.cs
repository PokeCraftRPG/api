using Bogus;
using PokeGame.Core;
using PokeGame.Core.Moves;
using PokeGame.Core.Worlds;

namespace PokeGame.Builders;

public class MoveBuilder
{
  private readonly Faker _faker = new();

  private WorldId? _worldId;
  private Guid? _id;
  private PokemonType? _type;
  private MoveCategory? _category;
  private string? _uniqueName;
  private DateTime? _createdOn;
  private UserId? _userId;
  private bool _displayNameSet;
  private string? _displayName;
  private bool _descriptionSet;
  private string? _description;
  private bool _accuracySet;
  private byte? _accuracy;
  private bool _powerSet;
  private byte? _power;
  private bool _powerPointsSet;
  private byte? _powerPoints;

  public MoveBuilder WithWorldId(WorldId worldId)
  {
    _worldId = worldId;
    return this;
  }

  public MoveBuilder WithWorld(World world)
  {
    _worldId = world.Id;
    return this;
  }

  public MoveBuilder WithId(Guid id)
  {
    _id = id;
    return this;
  }

  public MoveBuilder WithType(PokemonType type)
  {
    _type = type;
    return this;
  }

  public MoveBuilder WithCategory(MoveCategory category)
  {
    _category = category;
    return this;
  }

  public MoveBuilder WithUniqueName(string uniqueName)
  {
    _uniqueName = uniqueName;
    return this;
  }

  public MoveBuilder WithCreatedOn(DateTime createdOn)
  {
    _createdOn = createdOn;
    return this;
  }

  public MoveBuilder WithUserId(UserId userId)
  {
    _userId = userId;
    return this;
  }

  public MoveBuilder WithDisplayName(string? displayName)
  {
    _displayName = displayName;
    _displayNameSet = true;
    return this;
  }

  public MoveBuilder WithDescription(string? description)
  {
    _description = description;
    _descriptionSet = true;
    return this;
  }

  public MoveBuilder WithAccuracy(byte? accuracy)
  {
    _accuracy = accuracy;
    _accuracySet = true;
    return this;
  }

  public MoveBuilder WithPower(byte? power)
  {
    _power = power;
    _powerSet = true;
    return this;
  }

  public MoveBuilder WithPowerPoints(byte? powerPoints)
  {
    _powerPoints = powerPoints;
    _powerPointsSet = true;
    return this;
  }

  public Move Build()
  {
    WorldId worldId = _worldId ?? WorldId.NewId();
    MoveId moveId = new(worldId, _id ?? Guid.NewGuid());
    PokemonType type = _type ?? PokemonType.Normal;
    MoveCategory category = _category ?? MoveCategory.Physical;
    UniqueName uniqueName = new(_uniqueName ?? _faker.Internet.DomainWord());
    Move move = new(moveId, type, category, uniqueName, _createdOn, _userId);
    if (_displayNameSet || _descriptionSet || _accuracySet || _powerSet || _powerPointsSet)
    {
      move.Update(
        _displayNameSet ? new Optional<DisplayName>(DisplayName.TryCreate(_displayName)) : null,
        _descriptionSet ? new Optional<Description>(Description.TryCreate(_description)) : null,
        _accuracySet ? new Optional<Accuracy>(_accuracy is null ? null : new Accuracy(_accuracy.Value)) : null,
        _powerSet ? new Optional<Power>(_power is null ? null : new Power(_power.Value)) : null,
        _powerPointsSet ? new Optional<PowerPoints>(_powerPoints is null ? null : new PowerPoints(_powerPoints.Value)) : null);
    }

    return move;
  }
}
