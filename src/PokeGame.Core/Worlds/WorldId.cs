namespace PokeGame.Core.Worlds;

public sealed class WorldId : IEntityProvider
{
  public StreamId StreamId { get; }
  public string Value => StreamId.Value;

  public WorldId(StreamId streamId)
  {
    _ = EntityKey.Parse(streamId.Value, World.EntityType);
    StreamId = streamId;
  }

  public WorldId(string value)
  {
    _ = EntityKey.Parse(value, World.EntityType);
    StreamId = new StreamId(value);
  }

  public WorldId(Guid entityId)
  {
    EntityKey entity = new(World.EntityType, entityId);
    StreamId = new StreamId(entity.ToString());
  }

  public static WorldId NewId() => new(Guid.NewGuid());
  public Guid ToGuid() => EntityKey.Parse(Value).Id;

  public EntityKey GetEntityKey() => new(World.EntityType, ToGuid());

  public override bool Equals(object? obj) => obj is WorldId id && id.Value == Value;
  public override int GetHashCode() => Value.GetHashCode();
  public override string ToString() => Value;
}
