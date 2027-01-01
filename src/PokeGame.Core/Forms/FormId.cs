using PokeGame.Core.Worlds;

namespace PokeGame.Core.Forms;

public sealed class FormId : IEntityProvider
{
  public StreamId StreamId { get; }
  public string Value => StreamId.Value;

  public WorldId WorldId { get; }
  public Guid EntityId { get; }

  public FormId(StreamId streamId)
  {
    EntityKey entity = EntityKey.Parse(streamId.Value, Form.EntityType);

    StreamId = streamId;

    WorldId = entity.WorldId ?? throw new InvalidOperationException("A world is required.");
    EntityId = entity.Id;
  }

  public FormId(string value)
  {
    EntityKey entity = EntityKey.Parse(value, Form.EntityType);

    StreamId = new StreamId(value);

    WorldId = entity.WorldId ?? throw new InvalidOperationException("A world is required.");
    EntityId = entity.Id;
  }

  public FormId(WorldId worldId, Guid entityId)
  {
    EntityKey entity = new(Form.EntityType, entityId, worldId);

    StreamId = new StreamId(entity.ToString());

    WorldId = worldId;
    EntityId = entityId;
  }

  public static FormId NewId(WorldId worldId) => new(worldId, Guid.NewGuid());

  public EntityKey GetEntityKey() => new(Form.EntityType, EntityId, WorldId);

  public override bool Equals(object? obj) => obj is FormId id && id.Value == Value;
  public override int GetHashCode() => Value.GetHashCode();
  public override string ToString() => Value;
}
