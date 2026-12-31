namespace PokeGame.Core.Worlds;

[Trait(Traits.Category, Categories.Unit)]
public class WorldIdTests
{
  [Fact(DisplayName = "ctor: it should construct from an entity identifier and round-trip through string and StreamId.")]
  public void Given_EntityId_When_Constructed_Then_RoundTrips()
  {
    Guid entityId = Guid.NewGuid();

    WorldId fromGuid = new(entityId);
    WorldId fromString = new(fromGuid.Value);
    WorldId fromStreamId = new(fromGuid.StreamId);

    Assert.Equal(fromGuid, fromString);
    Assert.Equal(fromGuid, fromStreamId);
    Assert.Equal(fromGuid.GetHashCode(), fromString.GetHashCode());
    Assert.Equal(fromGuid.Value, fromGuid.ToString());
    Assert.Equal(entityId, fromGuid.ToGuid());
    Assert.StartsWith($"{World.EntityType}:", fromGuid.Value);

    EntityKey key = fromGuid.GetEntityKey();
    Assert.Equal(World.EntityType, key.Type);
    Assert.Equal(entityId, key.Id);
    Assert.Null(key.WorldId);
  }

  [Fact(DisplayName = "NewId: it should create a unique WorldId.")]
  public void Given_NewId_When_CalledTwice_Then_Distinct()
  {
    WorldId id1 = WorldId.NewId();
    WorldId id2 = WorldId.NewId();

    Assert.NotEqual(Guid.Empty, id1.ToGuid());
    Assert.NotEqual(id1, id2);
    Assert.False(id1.Equals(null));
    Assert.False(id1.Equals(id1.Value));
  }

  [Theory(DisplayName = "ctor: it should throw ArgumentException when parsing an invalid stream value.")]
  [InlineData("")]
  [InlineData("User:AAAAAAAAAAAAAAAAAAAAAA")]
  [InlineData("invalid-value")]
  public void Given_InvalidValue_When_Constructed_Then_ArgumentException(string value)
  {
    Assert.Throws<ArgumentException>(() => new WorldId(value));
  }

  [Fact(DisplayName = "ctor: it should throw when the stream identifier is not a world entity key.")]
  public void Given_NonWorldStreamId_When_Constructed_Then_ArgumentException()
  {
    StreamId streamId = StreamId.NewId();

    Assert.Throws<ArgumentException>(() => new WorldId(streamId));
  }
}
