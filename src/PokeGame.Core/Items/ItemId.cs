using PokeGame.Core.Worlds;

namespace PokeGame.Core.Items;

public sealed class ItemId : IEntityProvider
{
  public StreamId StreamId { get; }
  public string Value => StreamId.Value;

  public WorldId WorldId { get; }
  public Guid EntityId { get; }

  public ItemId(StreamId streamId)
  {
    EntityKey entity = EntityKey.Parse(streamId.Value, Item.EntityType);

    StreamId = streamId;

    WorldId = entity.WorldId ?? throw new InvalidOperationException("A world is required.");
    EntityId = entity.Id;
  }

  public ItemId(string value)
  {
    EntityKey entity = EntityKey.Parse(value, Item.EntityType);

    StreamId = new StreamId(value);

    WorldId = entity.WorldId ?? throw new InvalidOperationException("A world is required.");
    EntityId = entity.Id;
  }

  public ItemId(WorldId worldId, Guid entityId)
  {
    EntityKey entity = new(Item.EntityType, entityId, worldId);

    StreamId = new StreamId(entity.ToString());

    WorldId = worldId;
    EntityId = entityId;
  }

  public static ItemId NewId(WorldId worldId) => new(worldId, Guid.NewGuid());

  public EntityKey GetEntityKey() => new(Item.EntityType, EntityId, WorldId);

  public override bool Equals(object? obj) => obj is ItemId id && id.Value == Value;
  public override int GetHashCode() => Value.GetHashCode();
  public override string ToString() => Value;
}
