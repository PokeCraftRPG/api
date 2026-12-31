using Bogus;
using PokeGame.Core;
using PokeGame.Core.Regions;
using PokeGame.Core.Worlds;

namespace PokeGame.Builders;

public class RegionBuilder
{
  private readonly Faker _faker = new();

  private WorldId? _worldId;
  private Guid? _id;
  private string? _uniqueName;
  private DateTime? _createdOn;
  private UserId? _userId;
  private bool _displayNameSet;
  private string? _displayName;
  private bool _descriptionSet;
  private string? _description;

  public RegionBuilder WithWorldId(WorldId worldId)
  {
    _worldId = worldId;
    return this;
  }

  public RegionBuilder WithWorld(World world)
  {
    _worldId = world.Id;
    return this;
  }

  public RegionBuilder WithId(Guid id)
  {
    _id = id;
    return this;
  }

  public RegionBuilder WithUniqueName(string uniqueName)
  {
    _uniqueName = uniqueName;
    return this;
  }

  public RegionBuilder WithCreatedOn(DateTime createdOn)
  {
    _createdOn = createdOn;
    return this;
  }

  public RegionBuilder WithUserId(UserId userId)
  {
    _userId = userId;
    return this;
  }

  public RegionBuilder WithDisplayName(string? displayName)
  {
    _displayName = displayName;
    _displayNameSet = true;
    return this;
  }

  public RegionBuilder WithDescription(string? description)
  {
    _description = description;
    _descriptionSet = true;
    return this;
  }

  public Region Build()
  {
    WorldId worldId = _worldId ?? WorldId.NewId();
    RegionId regionId = new(worldId, _id ?? Guid.NewGuid());
    UniqueName uniqueName = new(_uniqueName ?? _faker.Internet.DomainWord());
    Region region = new(regionId, uniqueName, _createdOn, _userId);
    if (_displayNameSet || _descriptionSet)
    {
      region.Update(
        _displayNameSet ? new Optional<DisplayName>(DisplayName.TryCreate(_displayName)) : null,
        _descriptionSet ? new Optional<Description>(Description.TryCreate(_description)) : null);
    }

    return region;
  }
}
