using PokeGame.Core.Worlds;

namespace PokeGame.Core.Forms;

[Trait(Traits.Category, Categories.Unit)]
public class FormIdTests
{
  [Fact(DisplayName = "ctor: it should construct from WorldId and EntityId and round-trip through string and StreamId.")]
  public void Given_WorldAndEntityId_When_Constructed_Then_RoundTrips()
  {
    WorldId worldId = WorldId.NewId();
    Guid entityId = Guid.NewGuid();

    FormId fromParts = new(worldId, entityId);
    FormId fromString = new(fromParts.Value);
    FormId fromStreamId = new(fromParts.StreamId);

    Assert.Equal(worldId, fromParts.WorldId);
    Assert.Equal(entityId, fromParts.EntityId);
    Assert.Equal(fromParts, fromString);
    Assert.Equal(fromParts, fromStreamId);
    Assert.Equal(fromParts.GetHashCode(), fromString.GetHashCode());
    Assert.Equal(fromParts.Value, fromParts.ToString());
    Assert.StartsWith($"{worldId}|{Form.EntityType}:", fromParts.Value);

    EntityKey key = fromParts.GetEntityKey();
    Assert.Equal(Form.EntityType, key.Type);
    Assert.Equal(entityId, key.Id);
    Assert.Equal(worldId, key.WorldId);
  }

  [Fact(DisplayName = "NewId: it should create a unique FormId scoped to the world.")]
  public void Given_WorldId_When_NewId_Then_CreatedInWorld()
  {
    WorldId worldId = WorldId.NewId();
    FormId id1 = FormId.NewId(worldId);
    FormId id2 = FormId.NewId(worldId);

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
    FormId left = new(WorldId.NewId(), entityId);
    FormId right = new(WorldId.NewId(), entityId);

    Assert.NotEqual(left, right);
  }

  [Theory(DisplayName = "ctor: it should throw ArgumentException when parsing an invalid stream value.")]
  [InlineData("")]
  [InlineData("World:AAAAAAAAAAAAAAAAAAAAAA")]
  [InlineData("invalid-value")]
  public void Given_InvalidValue_When_Constructed_Then_ArgumentException(string value)
  {
    Assert.Throws<ArgumentException>(() => new FormId(value));
  }

  [Fact(DisplayName = "ctor: it should throw ArgumentException when the entity type is not Form.")]
  public void Given_UnexpectedType_When_Constructed_Then_ArgumentException()
  {
    WorldId worldId = WorldId.NewId();
    string value = new EntityKey("Variety", Guid.NewGuid(), worldId).ToString();

    Assert.Throws<ArgumentException>(() => new FormId(value));
  }

  [Fact(DisplayName = "ctor: it should throw InvalidOperationException when the form is not scoped to a world.")]
  public void Given_UnscopedForm_When_Constructed_Then_InvalidOperationException()
  {
    string value = new EntityKey(Form.EntityType, Guid.NewGuid()).ToString();

    InvalidOperationException fromString = Assert.Throws<InvalidOperationException>(() => new FormId(value));
    InvalidOperationException fromStreamId = Assert.Throws<InvalidOperationException>(() => new FormId(new StreamId(value)));

    Assert.Contains("world", fromString.Message, StringComparison.OrdinalIgnoreCase);
    Assert.Contains("world", fromStreamId.Message, StringComparison.OrdinalIgnoreCase);
  }

  [Fact(DisplayName = "ctor: it should throw when the stream identifier is not a form entity key.")]
  public void Given_NonFormStreamId_When_Constructed_Then_ArgumentException()
  {
    StreamId streamId = StreamId.NewId();

    Assert.Throws<ArgumentException>(() => new FormId(streamId));
  }
}
