using PokeGame.Core.Worlds;

namespace PokeGame.Core.Species;

public sealed class SpeciesId : IEntityProvider
{
  public StreamId StreamId { get; }
  public string Value => StreamId.Value;

  public WorldId WorldId { get; }
  public Guid EntityId { get; }

  public SpeciesId(StreamId streamId)
  {
    EntityKey entity = EntityKey.Parse(streamId.Value, PokemonSpecies.EntityType);

    StreamId = streamId;

    WorldId = entity.WorldId ?? throw new InvalidOperationException("A world is required.");
    EntityId = entity.Id;
  }

  public SpeciesId(string value)
  {
    EntityKey entity = EntityKey.Parse(value, PokemonSpecies.EntityType);

    StreamId = new StreamId(value);

    WorldId = entity.WorldId ?? throw new InvalidOperationException("A world is required.");
    EntityId = entity.Id;
  }

  public SpeciesId(WorldId worldId, Guid entityId)
  {
    EntityKey entity = new(PokemonSpecies.EntityType, entityId, worldId);

    StreamId = new StreamId(entity.ToString());

    WorldId = worldId;
    EntityId = entityId;
  }

  public static SpeciesId NewId(WorldId worldId) => new(worldId, Guid.NewGuid());

  public EntityKey GetEntityKey() => new(PokemonSpecies.EntityType, EntityId, WorldId);

  public override bool Equals(object? obj) => obj is SpeciesId id && id.Value == Value;
  public override int GetHashCode() => Value.GetHashCode();
  public override string ToString() => Value;
}
