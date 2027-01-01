using PokeGame.Core.Worlds;

namespace PokeGame.Core.Trainers;

public sealed class TrainerId : IEntityProvider
{
  public StreamId StreamId { get; }
  public string Value => StreamId.Value;

  public WorldId WorldId { get; }
  public Guid EntityId { get; }

  public TrainerId(StreamId streamId)
  {
    EntityKey entity = EntityKey.Parse(streamId.Value, Trainer.EntityType);

    StreamId = streamId;

    WorldId = entity.WorldId ?? throw new InvalidOperationException("A world is required.");
    EntityId = entity.Id;
  }

  public TrainerId(string value)
  {
    EntityKey entity = EntityKey.Parse(value, Trainer.EntityType);

    StreamId = new StreamId(value);

    WorldId = entity.WorldId ?? throw new InvalidOperationException("A world is required.");
    EntityId = entity.Id;
  }

  public TrainerId(WorldId worldId, Guid entityId)
  {
    EntityKey entity = new(Trainer.EntityType, entityId, worldId);

    StreamId = new StreamId(entity.ToString());

    WorldId = worldId;
    EntityId = entityId;
  }

  public static TrainerId NewId(WorldId worldId) => new(worldId, Guid.NewGuid());

  public EntityKey GetEntityKey() => new(Trainer.EntityType, EntityId, WorldId);

  public override bool Equals(object? obj) => obj is TrainerId id && id.Value == Value;
  public override int GetHashCode() => Value.GetHashCode();
  public override string ToString() => Value;
}
