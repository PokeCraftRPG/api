using PokeGame.Core.Worlds;

namespace PokeGame.Core.Abilities;

public sealed class AbilityId : IEntityProvider
{
  public StreamId StreamId { get; }
  public string Value => StreamId.Value;

  public WorldId WorldId { get; }
  public Guid EntityId { get; }

  public AbilityId(StreamId streamId)
  {
    EntityKey entity = EntityKey.Parse(streamId.Value, Ability.EntityType);

    StreamId = streamId;

    WorldId = entity.WorldId ?? throw new InvalidOperationException("A world is required.");
    EntityId = entity.Id;
  }

  public AbilityId(string value)
  {
    EntityKey entity = EntityKey.Parse(value, Ability.EntityType);

    StreamId = new StreamId(value);

    WorldId = entity.WorldId ?? throw new InvalidOperationException("A world is required.");
    EntityId = entity.Id;
  }

  public AbilityId(WorldId worldId, Guid entityId)
  {
    EntityKey entity = new(Ability.EntityType, entityId, worldId);

    StreamId = new StreamId(entity.ToString());

    WorldId = worldId;
    EntityId = entityId;
  }

  public static AbilityId NewId(WorldId worldId) => new(worldId, Guid.NewGuid());

  public EntityKey GetEntityKey() => new(Ability.EntityType, EntityId, WorldId);

  public override bool Equals(object? obj) => obj is AbilityId id && id.Value == Value;
  public override int GetHashCode() => Value.GetHashCode();
  public override string ToString() => Value;
}
