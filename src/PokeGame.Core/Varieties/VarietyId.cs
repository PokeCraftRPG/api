using PokeGame.Core.Worlds;

namespace PokeGame.Core.Varieties;

public sealed class VarietyId : IEntityProvider
{
  public StreamId StreamId { get; }
  public string Value => StreamId.Value;

  public WorldId WorldId { get; }
  public Guid EntityId { get; }

  public VarietyId(StreamId streamId)
  {
    EntityKey entity = EntityKey.Parse(streamId.Value, Variety.EntityType);

    StreamId = streamId;

    WorldId = entity.WorldId ?? throw new InvalidOperationException("A world is required.");
    EntityId = entity.Id;
  }

  public VarietyId(string value)
  {
    EntityKey entity = EntityKey.Parse(value, Variety.EntityType);

    StreamId = new StreamId(value);

    WorldId = entity.WorldId ?? throw new InvalidOperationException("A world is required.");
    EntityId = entity.Id;
  }

  public VarietyId(WorldId worldId, Guid entityId)
  {
    EntityKey entity = new(Variety.EntityType, entityId, worldId);

    StreamId = new StreamId(entity.ToString());

    WorldId = worldId;
    EntityId = entityId;
  }

  public static VarietyId NewId(WorldId worldId) => new(worldId, Guid.NewGuid());

  public EntityKey GetEntityKey() => new(Variety.EntityType, EntityId, WorldId);

  public override bool Equals(object? obj) => obj is VarietyId id && id.Value == Value;
  public override int GetHashCode() => Value.GetHashCode();
  public override string ToString() => Value;
}
