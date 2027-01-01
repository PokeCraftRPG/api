using Bogus;
using PokeGame.Core;
using PokeGame.Core.Abilities;
using PokeGame.Core.Worlds;

namespace PokeGame.Builders;

public class AbilityBuilder
{
  private readonly Faker _faker = new();

  private WorldId? _worldId;
  private Guid? _id;
  private string? _key;
  private DateTime? _createdOn;
  private UserId? _userId;
  private bool _displayNameSet;
  private string? _displayName;
  private bool _descriptionSet;
  private string? _description;

  public AbilityBuilder WithWorldId(WorldId worldId)
  {
    _worldId = worldId;
    return this;
  }

  public AbilityBuilder WithWorld(World world)
  {
    _worldId = world.Id;
    return this;
  }

  public AbilityBuilder WithId(Guid id)
  {
    _id = id;
    return this;
  }

  public AbilityBuilder WithKey(string key)
  {
    _key = key;
    return this;
  }

  public AbilityBuilder WithCreatedOn(DateTime createdOn)
  {
    _createdOn = createdOn;
    return this;
  }

  public AbilityBuilder WithUserId(UserId userId)
  {
    _userId = userId;
    return this;
  }

  public AbilityBuilder WithDisplayName(string? displayName)
  {
    _displayName = displayName;
    _displayNameSet = true;
    return this;
  }

  public AbilityBuilder WithDescription(string? description)
  {
    _description = description;
    _descriptionSet = true;
    return this;
  }

  public Ability Build()
  {
    WorldId worldId = _worldId ?? WorldId.NewId();
    AbilityId abilityId = new(worldId, _id ?? Guid.NewGuid());
    Key key = new(_key ?? _faker.Internet.DomainWord());
    Ability ability = new(abilityId, key, _createdOn, _userId);
    if (_displayNameSet || _descriptionSet)
    {
      ability.Update(
        _displayNameSet ? new Optional<DisplayName>(DisplayName.TryCreate(_displayName)) : null,
        _descriptionSet ? new Optional<Description>(Description.TryCreate(_description)) : null);
    }

    return ability;
  }
}
