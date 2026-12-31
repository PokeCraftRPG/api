using Bogus;
using PokeGame.Core;
using PokeGame.Core.Worlds;

namespace PokeGame.Builders;

public class EntityKeyBuilder
{
  private readonly Faker _faker = new();

  private string? _type;
  private Guid? _id;
  private WorldId? _worldId;
  private bool _worldIdSet;

  public EntityKeyBuilder WithType(string type)
  {
    _type = type;
    return this;
  }

  public EntityKeyBuilder WithId(Guid id)
  {
    _id = id;
    return this;
  }

  public EntityKeyBuilder WithWorldId(WorldId? worldId)
  {
    _worldId = worldId;
    _worldIdSet = true;
    return this;
  }

  public EntityKey Build()
  {
    string type = _type ?? _faker.Random.String2(8, "abcdefghijklmnopqrstuvwxyz");
    Guid id = _id ?? Guid.NewGuid();
    return new EntityKey(type, id, _worldIdSet ? _worldId : null);
  }
}
