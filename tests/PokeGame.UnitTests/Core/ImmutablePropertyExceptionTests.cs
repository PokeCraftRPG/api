using PokeGame.Builders;
using PokeGame.Core.Varieties;
using PokeGame.Core.Worlds;

namespace PokeGame.Core;

[Trait(Traits.Category, Categories.Unit)]
public class ImmutablePropertyExceptionTests
{
  [Fact(DisplayName = "It should expose the entity identity and the attempted property values.")]
  public void Given_EntityAndValues_When_ctor_Then_DetailsStored()
  {
    Variety variety = new VarietyBuilder().WithKey("pikachu").Build();
    Guid expected = Guid.NewGuid();
    Guid attempted = Guid.NewGuid();

    ImmutablePropertyException<Guid> exception = new(variety, expected, attempted, "MoveId");

    Assert.IsAssignableFrom<ImmutablePropertyException>(exception);
    Assert.IsAssignableFrom<ConflictException>(exception);
    Assert.Equal("The specified property cannot be changed.", exception.Message);
    Assert.Equal(variety.WorldId.ToGuid(), exception.Data["WorldId"]);
    Assert.Equal(Variety.EntityType, exception.Data["EntityType"]);
    Assert.Equal(variety.EntityId, exception.Data["EntityId"]);
    Assert.Equal(expected, exception.Data["ExpectedValue"]);
    Assert.Equal(attempted, exception.Data["AttemptedValue"]);
    Assert.Equal("MoveId", exception.Data["PropertyName"]);
  }

  [Fact(DisplayName = "It should store an empty world identifier when the entity is not scoped to a world.")]
  public void Given_UnscopedEntity_When_ctor_Then_WorldIdEmpty()
  {
    World world = new WorldBuilder().WithKey("kanto").Build();

    ImmutablePropertyException<string> exception = new(world, "kanto", "johto", "Key");

    Assert.Null(exception.Data["WorldId"]);
    Assert.Equal(World.EntityType, exception.Data["EntityType"]);
    Assert.Equal(world.EntityId, exception.Data["EntityId"]);
    Assert.Equal("kanto", exception.Data["ExpectedValue"]);
    Assert.Equal("johto", exception.Data["AttemptedValue"]);
    Assert.Equal("Key", exception.Data["PropertyName"]);
  }
}
