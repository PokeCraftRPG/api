using PokeGame.Core.Worlds;

namespace PokeGame.Core.Items;

[Trait(Traits.Category, Categories.Unit)]
public class ItemIdTests
{
  [Fact(DisplayName = "ctor: it should construct from WorldId and EntityId and round-trip through string and StreamId.")]
  public void Given_WorldAndEntityId_When_Constructed_Then_RoundTrips()
  {
    WorldId worldId = WorldId.NewId();
    Guid entityId = Guid.NewGuid();

    ItemId fromParts = new(worldId, entityId);
    ItemId fromString = new(fromParts.Value);
    ItemId fromStreamId = new(fromParts.StreamId);

    Assert.Equal(worldId, fromParts.WorldId);
    Assert.Equal(entityId, fromParts.EntityId);
    Assert.Equal(fromParts, fromString);
    Assert.Equal(fromParts, fromStreamId);
    Assert.Equal(fromParts.GetHashCode(), fromString.GetHashCode());
    Assert.Equal(fromParts.Value, fromParts.ToString());
    Assert.StartsWith($"{worldId}|{Item.EntityType}:", fromParts.Value);

    EntityKey key = fromParts.GetEntityKey();
    Assert.Equal(Item.EntityType, key.Type);
    Assert.Equal(entityId, key.Id);
    Assert.Equal(worldId, key.WorldId);
  }

  [Fact(DisplayName = "NewId: it should create a unique ItemId scoped to the world.")]
  public void Given_WorldId_When_NewId_Then_CreatedInWorld()
  {
    WorldId worldId = WorldId.NewId();
    ItemId id1 = ItemId.NewId(worldId);
    ItemId id2 = ItemId.NewId(worldId);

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
    ItemId left = new(WorldId.NewId(), entityId);
    ItemId right = new(WorldId.NewId(), entityId);

    Assert.NotEqual(left, right);
  }

  [Theory(DisplayName = "ctor: it should throw ArgumentException when parsing an invalid stream value.")]
  [InlineData("")]
  [InlineData("World:AAAAAAAAAAAAAAAAAAAAAA")]
  [InlineData("invalid-value")]
  public void Given_InvalidValue_When_Constructed_Then_ArgumentException(string value)
  {
    Assert.Throws<ArgumentException>(() => new ItemId(value));
  }

  [Fact(DisplayName = "ctor: it should throw ArgumentException when the entity type is not Item.")]
  public void Given_UnexpectedType_When_Constructed_Then_ArgumentException()
  {
    WorldId worldId = WorldId.NewId();
    string value = new EntityKey("Ability", Guid.NewGuid(), worldId).ToString();

    Assert.Throws<ArgumentException>(() => new ItemId(value));
  }

  [Fact(DisplayName = "ctor: it should throw InvalidOperationException when the item is not scoped to a world.")]
  public void Given_UnscopedItem_When_Constructed_Then_InvalidOperationException()
  {
    string value = new EntityKey(Item.EntityType, Guid.NewGuid()).ToString();

    InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => new ItemId(value));

    Assert.Contains("world", exception.Message, StringComparison.OrdinalIgnoreCase);
  }

  [Fact(DisplayName = "ctor: it should throw InvalidOperationException when the stream identifier is not scoped to a world.")]
  public void Given_UnscopedItemStreamId_When_Constructed_Then_InvalidOperationException()
  {
    StreamId streamId = new(new EntityKey(Item.EntityType, Guid.NewGuid()).ToString());

    InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => new ItemId(streamId));

    Assert.Contains("world", exception.Message, StringComparison.OrdinalIgnoreCase);
  }

  [Fact(DisplayName = "ctor: it should throw when the stream identifier is not an item entity key.")]
  public void Given_NonItemStreamId_When_Constructed_Then_ArgumentException()
  {
    StreamId streamId = StreamId.NewId();

    Assert.Throws<ArgumentException>(() => new ItemId(streamId));
  }
}
