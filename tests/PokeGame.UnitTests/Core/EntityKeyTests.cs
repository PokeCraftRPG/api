using Bogus;
using PokeGame.Builders;
using PokeGame.Core.Worlds;

namespace PokeGame.Core;

[Trait(Traits.Category, Categories.Unit)]
public class EntityKeyTests
{
  private readonly Faker _faker = new();

  [Fact(DisplayName = "It should construct an entity key from its type, identifier and world.")]
  public void Given_Arguments_When_ctor_Then_EntityKey()
  {
    string type = _faker.Random.String2(8, "abcdefghijklmnopqrstuvwxyz");
    Guid id = _faker.Random.Guid();
    WorldId worldId = WorldId.NewId();

    EntityKey entity = new EntityKeyBuilder().WithType(type).WithId(id).WithWorldId(worldId).Build();

    Assert.Equal(type, entity.Type);
    Assert.Equal(id, entity.Id);
    Assert.Equal(worldId, entity.WorldId);
  }

  [Fact(DisplayName = "Equals: it should compare the world, the type and the identifier.")]
  public void Given_Entities_When_Equals_Then_Compared()
  {
    string type = _faker.Random.String2(6, "abcdefghijklmnopqrstuvwxyz");
    Guid id = _faker.Random.Guid();
    WorldId worldId = WorldId.NewId();
    EntityKey left = new EntityKeyBuilder().WithType(type).WithId(id).WithWorldId(worldId).Build();
    EntityKey right = new EntityKeyBuilder().WithType(type).WithId(id).WithWorldId(worldId).Build();

    Assert.Equal(left, right);
    Assert.Equal(left.GetHashCode(), right.GetHashCode());
    Assert.True(left.Equals(left));
    Assert.False(left.Equals(null));
    Assert.False(left.Equals(type));
    Assert.NotEqual(left, new EntityKeyBuilder().WithType(type + "x").WithId(id).WithWorldId(worldId).Build());
    Assert.NotEqual(left, new EntityKeyBuilder().WithType(type).WithId(_faker.Random.Guid()).WithWorldId(worldId).Build());
    Assert.NotEqual(left, new EntityKeyBuilder().WithType(type).WithId(id).Build());
  }

  [Theory(DisplayName = "ToString: it should return the world scope and the entity reference.")]
  [InlineData(false)]
  [InlineData(true)]
  public void Given_EntityKey_When_ToString_Then_Reference(bool hasWorld)
  {
    string type = "Trainer";
    Guid id = _faker.Random.Guid();
    WorldId? worldId = hasWorld ? WorldId.NewId() : null;
    EntityKeyBuilder builder = new EntityKeyBuilder().WithType(type).WithId(id);
    if (hasWorld)
    {
      builder.WithWorldId(worldId);
    }
    EntityKey entity = builder.Build();

    string reference = string.Join(':', type, StringHelper.ToBase64Url(id));
    string expected = worldId is not null
      ? string.Join('|', worldId, reference)
      : reference;

    Assert.Equal(expected, entity.ToString());
    Assert.DoesNotContain('+', entity.ToString());
    Assert.DoesNotContain('/', entity.ToString());
    Assert.DoesNotContain('=', entity.ToString());
  }

  [Fact(DisplayName = "Parse: it should round-trip an unscoped and a world-scoped key.")]
  public void Given_SerializedKey_When_Parse_Then_RoundTrips()
  {
    Guid id = _faker.Random.Guid();
    WorldId worldId = WorldId.NewId();
    EntityKey unscoped = new("Trainer", id);
    EntityKey scoped = new("Trainer", id, worldId);

    EntityKey parsedUnscoped = EntityKey.Parse(unscoped.ToString(), "Trainer");
    EntityKey parsedScoped = EntityKey.Parse(scoped.ToString(), "Trainer");

    Assert.Equal(unscoped, parsedUnscoped);
    Assert.Equal(scoped, parsedScoped);
    Assert.Equal(worldId, parsedScoped.WorldId);
  }

  [Fact(DisplayName = "Equals: it should distinguish the type casing and an empty world identifier.")]
  public void Given_Boundaries_When_Equals_Then_Compared()
  {
    Guid id = _faker.Random.Guid();
    EntityKey lower = new EntityKeyBuilder().WithType("trainer").WithId(id).Build();
    EntityKey upper = new EntityKeyBuilder().WithType("Trainer").WithId(id).Build();
    EntityKey emptyWorld = new EntityKeyBuilder().WithType("Trainer").WithId(id).WithWorldId(new WorldId(Guid.Empty)).Build();
    EntityKey noWorld = new EntityKeyBuilder().WithType("Trainer").WithId(id).Build();

    Assert.NotEqual(lower, upper);
    Assert.NotEqual(emptyWorld, noWorld);
    Assert.Equal(Guid.Empty, new EntityKeyBuilder().WithType("Trainer").WithId(Guid.Empty).Build().Id);
  }

  [Fact(DisplayName = "ToString: it should keep separator characters that belong to the type.")]
  public void Given_TypeWithSeparators_When_ToString_Then_NotEscaped()
  {
    Guid id = _faker.Random.Guid();
    EntityKey entity = new EntityKeyBuilder().WithType("Trainer:Extra").WithId(id).Build();

    Assert.StartsWith("Trainer:Extra:", entity.ToString());
    Assert.StartsWith(":", new EntityKeyBuilder().WithType(string.Empty).WithId(id).Build().ToString());
  }

  [Theory(DisplayName = "Parse: it should throw ArgumentException when the value is invalid.")]
  [InlineData("")]
  [InlineData("Trainer")]
  [InlineData("World:AAAAAAAAAAAAAAAAAAAAAA|Trainer:AAAAAAAAAAAAAAAAAAAAAA|Extra:AAAAAAAAAAAAAAAAAAAAAA")]
  public void Given_InvalidValue_When_Parse_Then_ArgumentException(string value)
  {
    Assert.Throws<ArgumentException>(() => EntityKey.Parse(value));
  }

  [Fact(DisplayName = "Parse: it should throw FormatException when the identifier is not valid Base64Url.")]
  public void Given_InvalidBase64Url_When_Parse_Then_FormatException()
  {
    Assert.Throws<FormatException>(() => EntityKey.Parse("Trainer:not-a-guid"));
  }

  [Fact(DisplayName = "Parse: it should throw ArgumentException when the entity type is unexpected.")]
  public void Given_UnexpectedType_When_Parse_Then_ArgumentException()
  {
    EntityKey entity = new("Trainer", Guid.NewGuid());

    ArgumentException exception = Assert.Throws<ArgumentException>(() => EntityKey.Parse(entity.ToString(), "World"));

    Assert.Contains("Trainer", exception.Message);
    Assert.Contains("World", exception.Message);
  }
}
