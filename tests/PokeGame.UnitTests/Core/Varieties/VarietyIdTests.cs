using PokeGame.Core.Worlds;

namespace PokeGame.Core.Varieties;

[Trait(Traits.Category, Categories.Unit)]
public class VarietyIdTests
{
  [Fact(DisplayName = "ctor: it should construct from WorldId and EntityId and round-trip through string and StreamId.")]
  public void Given_WorldAndEntityId_When_Constructed_Then_RoundTrips()
  {
    WorldId worldId = WorldId.NewId();
    Guid entityId = Guid.NewGuid();

    VarietyId fromParts = new(worldId, entityId);
    VarietyId fromString = new(fromParts.Value);
    VarietyId fromStreamId = new(fromParts.StreamId);

    Assert.Equal(worldId, fromParts.WorldId);
    Assert.Equal(entityId, fromParts.EntityId);
    Assert.Equal(fromParts, fromString);
    Assert.Equal(fromParts, fromStreamId);
    Assert.Equal(fromParts.GetHashCode(), fromString.GetHashCode());
    Assert.Equal(fromParts.Value, fromParts.ToString());
    Assert.StartsWith($"{worldId}|{Variety.EntityType}:", fromParts.Value);

    EntityKey key = fromParts.GetEntityKey();
    Assert.Equal(Variety.EntityType, key.Type);
    Assert.Equal(entityId, key.Id);
    Assert.Equal(worldId, key.WorldId);
  }

  [Fact(DisplayName = "NewId: it should create a unique VarietyId scoped to the world.")]
  public void Given_WorldId_When_NewId_Then_CreatedInWorld()
  {
    WorldId worldId = WorldId.NewId();
    VarietyId id1 = VarietyId.NewId(worldId);
    VarietyId id2 = VarietyId.NewId(worldId);

    Assert.Equal(worldId, id1.WorldId);
    Assert.NotEqual(Guid.Empty, id1.EntityId);
    Assert.NotEqual(id1, id2);
    Assert.False(id1.Equals(null));
    Assert.False(id1.Equals(id1.Value));
  }

  [Fact(DisplayName = "Equals: it should distinguish the same entity identifier in different worlds.")]
  public void Given_SameEntityInDifferentWorlds_When_Equals_Then_NotEqual()
  {
    Guid entityId = Guid.NewGuid();
    VarietyId left = new(WorldId.NewId(), entityId);
    VarietyId right = new(WorldId.NewId(), entityId);

    Assert.NotEqual(left, right);
  }

  [Theory(DisplayName = "ctor: it should throw ArgumentException when parsing an invalid stream value.")]
  [InlineData("")]
  [InlineData("World:AAAAAAAAAAAAAAAAAAAAAA")]
  [InlineData("invalid-value")]
  public void Given_InvalidValue_When_Constructed_Then_ArgumentException(string value)
  {
    Assert.Throws<ArgumentException>(() => new VarietyId(value));
  }

  [Fact(DisplayName = "ctor: it should throw ArgumentException when the entity type is not Variety.")]
  public void Given_UnexpectedType_When_Constructed_Then_ArgumentException()
  {
    WorldId worldId = WorldId.NewId();
    string value = new EntityKey("Region", Guid.NewGuid(), worldId).ToString();

    Assert.Throws<ArgumentException>(() => new VarietyId(value));
  }

  [Fact(DisplayName = "ctor: it should throw InvalidOperationException when the variety is not scoped to a world.")]
  public void Given_UnscopedVariety_When_Constructed_Then_InvalidOperationException()
  {
    string value = new EntityKey(Variety.EntityType, Guid.NewGuid()).ToString();

    InvalidOperationException fromString = Assert.Throws<InvalidOperationException>(() => new VarietyId(value));
    InvalidOperationException fromStreamId = Assert.Throws<InvalidOperationException>(() => new VarietyId(new StreamId(value)));

    Assert.Contains("world", fromString.Message, StringComparison.OrdinalIgnoreCase);
    Assert.Contains("world", fromStreamId.Message, StringComparison.OrdinalIgnoreCase);
  }

  [Fact(DisplayName = "ctor: it should throw when the stream identifier is not a variety entity key.")]
  public void Given_NonVarietyStreamId_When_Constructed_Then_ArgumentException()
  {
    StreamId streamId = StreamId.NewId();

    Assert.Throws<ArgumentException>(() => new VarietyId(streamId));
  }
}
