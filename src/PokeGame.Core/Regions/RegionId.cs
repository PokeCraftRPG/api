using PokeGame.Core.Worlds;

namespace PokeGame.Core.Regions;

public sealed class RegionId : IEntityProvider
{
  public StreamId StreamId { get; }
  public string Value => StreamId.Value;

  public WorldId WorldId { get; }
  public Guid EntityId { get; }

  public RegionId(StreamId streamId)
  {
    EntityKey entity = EntityKey.Parse(streamId.Value, Region.EntityType);

    StreamId = streamId;

    WorldId = entity.WorldId ?? throw new InvalidOperationException("A world is required.");
    EntityId = entity.Id;
  }

  public RegionId(string value)
  {
    EntityKey entity = EntityKey.Parse(value, Region.EntityType);

    StreamId = new StreamId(value);

    WorldId = entity.WorldId ?? throw new InvalidOperationException("A world is required.");
    EntityId = entity.Id;
  }

  public RegionId(WorldId worldId, Guid entityId)
  {
    EntityKey entity = new(Region.EntityType, entityId, worldId);

    StreamId = new StreamId(entity.ToString());

    WorldId = worldId;
    EntityId = entityId;
  }

  public static RegionId NewId(WorldId worldId) => new(worldId, Guid.NewGuid());

  public EntityKey GetEntityKey() => new(Region.EntityType, EntityId, WorldId);

  public override bool Equals(object? obj) => obj is RegionId id && id.Value == Value;
  public override int GetHashCode() => Value.GetHashCode();
  public override string ToString() => Value;
}
