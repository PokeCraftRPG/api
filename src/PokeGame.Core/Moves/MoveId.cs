using PokeGame.Core.Worlds;

namespace PokeGame.Core.Moves;

public sealed class MoveId : IEntityProvider
{
  public StreamId StreamId { get; }
  public string Value => StreamId.Value;

  public WorldId WorldId { get; }
  public Guid EntityId { get; }

  public MoveId(StreamId streamId)
  {
    EntityKey entity = EntityKey.Parse(streamId.Value, Move.EntityType);

    StreamId = streamId;

    WorldId = entity.WorldId ?? throw new InvalidOperationException("A world is required.");
    EntityId = entity.Id;
  }

  public MoveId(string value)
  {
    EntityKey entity = EntityKey.Parse(value, Move.EntityType);

    StreamId = new StreamId(value);

    WorldId = entity.WorldId ?? throw new InvalidOperationException("A world is required.");
    EntityId = entity.Id;
  }

  public MoveId(WorldId worldId, Guid entityId)
  {
    EntityKey entity = new(Move.EntityType, entityId, worldId);

    StreamId = new StreamId(entity.ToString());

    WorldId = worldId;
    EntityId = entityId;
  }

  public static MoveId NewId(WorldId worldId) => new(worldId, Guid.NewGuid());

  public EntityKey GetEntityKey() => new(Move.EntityType, EntityId, WorldId);

  public override bool Equals(object? obj) => obj is MoveId id && id.Value == Value;
  public override int GetHashCode() => Value.GetHashCode();
  public override string ToString() => Value;
}
