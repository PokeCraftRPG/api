using PokeGame.Builders;
using PokeGame.Core.Regions;
using PokeGame.Core.Species;

namespace PokeGame.Core;

[Trait(Traits.Category, Categories.Unit)]
public class WorldMismatchExceptionTests
{
  [Fact(DisplayName = "ctor: it should capture both entity identities and the parameter name.")]
  public void Given_Entities_When_ctor_Then_DetailsStored()
  {
    PokemonSpecies species = new SpeciesBuilder().WithKey("pikachu").Build();
    Region region = new RegionBuilder().WithKey("alola").Build();

    WorldMismatchException exception = new(species, region, "region");

    Assert.Equal("The entities do not belong to the same world.", exception.Message);
    Assert.Equal(species.WorldId, exception.Data["SourceWorldId"]);
    Assert.Equal(PokemonSpecies.EntityType, exception.Data["SourceEntityType"]);
    Assert.Equal(species.EntityId, exception.Data["SourceEntityId"]);
    Assert.Equal(region.WorldId, exception.Data["TargetWorldId"]);
    Assert.Equal(Region.EntityType, exception.Data["TargetEntityType"]);
    Assert.Equal(region.EntityId, exception.Data["TargetEntityId"]);
    Assert.Equal("region", exception.Data["ParamName"]);
  }

  [Fact(DisplayName = "ThrowIfMismatch: it should ignore entities that belong to the same world.")]
  public void Given_SameWorld_When_ThrowIfMismatch_Then_Ignored()
  {
    PokemonSpecies species = new SpeciesBuilder().WithKey("pikachu").Build();
    Region region = new RegionBuilder().WithWorldId(species.WorldId).WithKey("kanto").Build();

    WorldMismatchException.ThrowIfMismatch(species, region);
  }

  [Fact(DisplayName = "ThrowIfMismatch: it should throw when the entities belong to different worlds.")]
  public void Given_DifferentWorlds_When_ThrowIfMismatch_Then_WorldMismatchException()
  {
    PokemonSpecies species = new SpeciesBuilder().WithKey("pikachu").Build();
    Region region = new RegionBuilder().WithKey("alola").Build();

    WorldMismatchException exception = Assert.Throws<WorldMismatchException>(
      () => WorldMismatchException.ThrowIfMismatch(species, region));

    Assert.Equal(species.WorldId, exception.Data["SourceWorldId"]);
    Assert.Equal(region.WorldId, exception.Data["TargetWorldId"]);
    Assert.Equal("region", exception.Data["ParamName"]);
  }
}
