using Bogus;
using PokeGame.Core;
using PokeGame.Core.Worlds;

namespace PokeGame.Builders;

public class WorldBuilder
{
  private readonly Faker _faker = new();

  private Guid? _id;
  private UserId? _ownerId;
  private string? _uniqueName;
  private DateTime? _createdOn;

  public WorldBuilder WithId(Guid id)
  {
    _id = id;
    return this;
  }

  public WorldBuilder WithOwnerId(UserId ownerId)
  {
    _ownerId = ownerId;
    return this;
  }

  public WorldBuilder WithUniqueName(string uniqueName)
  {
    _uniqueName = uniqueName;
    return this;
  }

  public WorldBuilder WithCreatedOn(DateTime createdOn)
  {
    _createdOn = createdOn;
    return this;
  }

  public World Build()
  {
    WorldId worldId = new(_id ?? Guid.NewGuid());
    UserId ownerId = _ownerId ?? new UserId(Guid.NewGuid());
    UniqueName uniqueName = new(_uniqueName ?? _faker.Internet.DomainWord());
    return new World(worldId, ownerId, uniqueName, _createdOn);
  }
}
