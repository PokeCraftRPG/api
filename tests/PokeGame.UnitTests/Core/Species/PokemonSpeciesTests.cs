using Bogus;
using PokeGame.Builders;
using PokeGame.Core.Regions;
using PokeGame.Core.Species.Events;
using PokeGame.Core.Worlds;

namespace PokeGame.Core.Species;

[Trait(Traits.Category, Categories.Unit)]
public class PokemonSpeciesTests
{
  private readonly Faker _faker = new();

  [Fact(DisplayName = "It should construct a species from its id, number, category and key.")]
  public void Given_Arguments_When_ctor_Then_Species()
  {
    World world = new WorldBuilder().WithKey("kanto").Build();
    SpeciesId id = SpeciesId.NewId(world.Id);
    DateTime createdOn = new(2026, 2, 3, 4, 5, 6, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    PokemonSpecies species = new(id, new Number(25), SpeciesCategory.Standard, new Key("  pikachu  "), createdOn: createdOn, userId: userId);

    Assert.Equal(id, species.Id);
    Assert.Equal(world.Id, species.WorldId);
    Assert.Equal(id.EntityId, species.EntityId);
    Assert.Equal(25, species.Number.Value);
    Assert.Equal(SpeciesCategory.Standard, species.Category);
    Assert.Equal("pikachu", species.Key.Value);
    Assert.Null(species.Name);
    Assert.Null(species.Description);
    Assert.Equal((byte)0, species.BaseFriendship.Value);
    Assert.Equal(CatchRate.MaximumValue, species.CatchRate.Value);
    Assert.Equal(GrowthRate.MediumFast, species.GrowthRate);
    Assert.Equal(EggGroup.NoEggsDiscovered, species.Eggs.PrimaryGroup);
    Assert.Null(species.Eggs.SecondaryGroup);
    Assert.Equal(SpeciesEggs.MaximumCycles, species.Eggs.Cycles);
    Assert.Empty(species.RegionalNumbers);
    Assert.Equal(1, species.Version);
    Assert.Equal(createdOn, species.CreatedOn);
    Assert.Equal(userId, species.CreatedBy);
    Assert.False(species.IsDeleted);

    EntityKey entity = species.GetEntityKey();
    Assert.Equal(PokemonSpecies.EntityType, entity.Type);
    Assert.Equal(id.EntityId, entity.Id);
    Assert.Equal(world.Id, entity.WorldId);

    SpeciesCreated created = Assert.IsType<SpeciesCreated>(Assert.Single(species.Changes));
    Assert.Equal(25, created.Number.Value);
    Assert.Equal(SpeciesCategory.Standard, created.Category);
    Assert.Equal("pikachu", created.Key.Value);
  }

  [Fact(DisplayName = "It should generate an identifier and leave the actor empty when none is supplied.")]
  public void Given_Defaults_When_ctor_Then_GeneratedIdAndEmptyActor()
  {
    PokemonSpecies species = new SpeciesBuilder().WithKey("defaults").WithNumber(1).Build();

    Assert.NotEqual(Guid.Empty, species.EntityId);
    Assert.Equal("defaults", species.Key.Value);
    Assert.Equal(species.WorldId, species.GetEntityKey().WorldId);
    Assert.Equal(1, species.Number.Value);
    Assert.Equal(SpeciesCategory.Standard, species.Category);
    Assert.Null(species.CreatedBy);
  }

  [Theory(DisplayName = "It should accept every defined species category.")]
  [InlineData(SpeciesCategory.Standard)]
  [InlineData(SpeciesCategory.Baby)]
  [InlineData(SpeciesCategory.Legendary)]
  [InlineData(SpeciesCategory.Mythical)]
  public void Given_DefinedCategory_When_ctor_Then_CategoryStored(SpeciesCategory category)
  {
    PokemonSpecies species = new SpeciesBuilder().WithCategory(category).WithKey("categorized").Build();

    Assert.Equal(category, species.Category);
    SpeciesCreated created = Assert.IsType<SpeciesCreated>(Assert.Single(species.Changes));
    Assert.Equal(category, created.Category);
  }

  [Theory(DisplayName = "It should throw ArgumentOutOfRangeException when the species category is not defined.")]
  [InlineData((SpeciesCategory)(-1))]
  [InlineData((SpeciesCategory)99)]
  public void Given_UndefinedCategory_When_ctor_Then_ArgumentOutOfRangeException(SpeciesCategory category)
  {
    SpeciesId id = SpeciesId.NewId(WorldId.NewId());

    ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(
      () => new PokemonSpecies(id, new Number(1), category, new Key("pikachu")));

    Assert.Equal("category", exception.ParamName);
  }

  [Theory(DisplayName = "It should accept a Pokédex number at the inclusive bounds.")]
  [InlineData(Number.MinimumValue)]
  [InlineData(Number.MaximumValue)]
  public void Given_BoundaryNumber_When_ctor_Then_NumberStored(int number)
  {
    PokemonSpecies species = new SpeciesBuilder().WithNumber(number).WithKey("numbered").Build();

    Assert.Equal(number, species.Number.Value);
    SpeciesCreated created = Assert.IsType<SpeciesCreated>(Assert.Single(species.Changes));
    Assert.Equal(number, created.Number.Value);
  }

  [Fact(DisplayName = "It should throw when reading the number before initialization.")]
  public void Given_Uninitialized_When_AccessingNumber_Then_InvalidOperationException()
  {
    PokemonSpecies species = new();

    Assert.Throws<InvalidOperationException>(() => species.Number);
  }

  [Fact(DisplayName = "It should throw when reading the key before initialization.")]
  public void Given_Uninitialized_When_AccessingKey_Then_InvalidOperationException()
  {
    PokemonSpecies species = new();

    Assert.Throws<InvalidOperationException>(() => species.Key);
  }

  [Fact(DisplayName = "It should throw when reading the identifier before initialization.")]
  public void Given_Uninitialized_When_AccessingId_Then_ArgumentException()
  {
    PokemonSpecies species = new();

    Assert.Throws<ArgumentException>(() => species.Id);
  }

  [Fact(DisplayName = "SetKey: it should ignore a value that is unchanged.")]
  public void Given_SameKey_When_SetKey_Then_Ignored()
  {
    PokemonSpecies species = new SpeciesBuilder().WithKey("pikachu").Build();
    species.ClearChanges();

    species.SetKey(new Key("  pikachu  "));

    Assert.False(species.HasChanges);
    Assert.Equal("pikachu", species.Key.Value);
    Assert.Equal(1, species.Version);
  }

  [Fact(DisplayName = "SetKey: it should change the key and record an event.")]
  public void Given_NewKey_When_SetKey_Then_Changed()
  {
    PokemonSpecies species = new SpeciesBuilder().WithKey("pikachu").Build();
    species.ClearChanges();
    DateTime changedOn = new(2026, 4, 5, 6, 7, 8, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    species.SetKey(new Key("raichu"), changedOn, userId);

    Assert.Equal("raichu", species.Key.Value);
    Assert.Equal(2, species.Version);
    Assert.Equal(changedOn, species.UpdatedOn);
    Assert.Equal(userId, species.UpdatedBy);
    SpeciesKeyChanged changed = Assert.IsType<SpeciesKeyChanged>(Assert.Single(species.Changes));
    Assert.Equal("raichu", changed.Key.Value);
  }

  [Fact(DisplayName = "SetKey: it should throw when the species has not been initialized.")]
  public void Given_Uninitialized_When_SetKey_Then_InvalidOperationException()
  {
    PokemonSpecies species = new();

    Assert.Throws<InvalidOperationException>(() => species.SetKey(new Key("pikachu")));
  }

  [Fact(DisplayName = "SetBreeding: it should ignore a value that is unchanged, including the default eggs.")]
  public void Given_SameBreeding_When_SetBreeding_Then_Ignored()
  {
    PokemonSpecies species = new SpeciesBuilder().WithKey("pikachu").Build();
    species.ClearChanges();

    species.SetBreeding(new SpeciesEggs());
    Assert.False(species.HasChanges);
    Assert.Equal(EggGroup.NoEggsDiscovered, species.Eggs.PrimaryGroup);

    SpeciesEggs eggs = new(EggGroup.Field, EggGroup.Fairy, 10);
    species.SetBreeding(eggs);
    species.ClearChanges();
    species.SetBreeding(new SpeciesEggs(EggGroup.Field, EggGroup.Fairy, 10));

    Assert.False(species.HasChanges);
    Assert.Equal(EggGroup.Field, species.Eggs.PrimaryGroup);
    Assert.Equal(EggGroup.Fairy, species.Eggs.SecondaryGroup);
    Assert.Equal((byte)10, species.Eggs.Cycles);
    Assert.Equal(2, species.Version);
  }

  [Fact(DisplayName = "SetBreeding: it should store breeding data and record an event.")]
  public void Given_Breeding_When_SetBreeding_Then_Changed()
  {
    PokemonSpecies species = new SpeciesBuilder().WithKey("pikachu").Build();
    species.ClearChanges();
    DateTime changedOn = new(2026, 4, 5, 6, 7, 8, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());
    SpeciesEggs eggs = new(EggGroup.Field, EggGroup.Fairy, SpeciesEggs.MinimumCycles);

    species.SetBreeding(eggs, changedOn, userId);

    Assert.Equal(eggs, species.Eggs);
    Assert.Equal(changedOn, species.UpdatedOn);
    Assert.Equal(userId, species.UpdatedBy);
    SpeciesBreedingChanged changed = Assert.IsType<SpeciesBreedingChanged>(Assert.Single(species.Changes));
    Assert.Equal(eggs, changed.Eggs);
  }

  [Fact(DisplayName = "SetBreeding: it should replace breeding data, including Ditto and undiscovered eggs.")]
  public void Given_Breeding_When_SetBreeding_Then_Replaced()
  {
    PokemonSpecies species = new SpeciesBuilder()
      .WithKey("ditto")
      .WithBreeding(new SpeciesEggs(EggGroup.Ditto))
      .Build();
    species.ClearChanges();

    species.SetBreeding(new SpeciesEggs(EggGroup.NoEggsDiscovered, cycles: SpeciesEggs.MaximumCycles));

    Assert.Equal(EggGroup.NoEggsDiscovered, species.Eggs.PrimaryGroup);
    Assert.Null(species.Eggs.SecondaryGroup);
    SpeciesBreedingChanged replaced = Assert.IsType<SpeciesBreedingChanged>(Assert.Single(species.Changes));
    Assert.Equal(EggGroup.NoEggsDiscovered, replaced.Eggs.PrimaryGroup);
  }

  [Fact(DisplayName = "SetProgression: it should ignore values that are unchanged, including the defaults.")]
  public void Given_SameProgression_When_SetProgression_Then_Ignored()
  {
    PokemonSpecies species = new SpeciesBuilder().WithKey("pikachu").Build();
    species.ClearChanges();

    species.SetProgression(new Friendship(), new CatchRate(), GrowthRate.MediumFast);
    Assert.False(species.HasChanges);
    Assert.Equal((byte)0, species.BaseFriendship.Value);
    Assert.Equal(CatchRate.MaximumValue, species.CatchRate.Value);
    Assert.Equal(GrowthRate.MediumFast, species.GrowthRate);

    species.SetProgression(new Friendship(70), new CatchRate(190), GrowthRate.MediumFast);
    species.ClearChanges();
    species.SetProgression(new Friendship(70), new CatchRate(190), GrowthRate.MediumFast);

    Assert.False(species.HasChanges);
    Assert.Equal((byte)70, species.BaseFriendship.Value);
    Assert.Equal((byte)190, species.CatchRate.Value);
    Assert.Equal(GrowthRate.MediumFast, species.GrowthRate);
    Assert.Equal(2, species.Version);
  }

  [Theory(DisplayName = "SetProgression: it should store progression at the inclusive bounds and record an event.")]
  [InlineData((byte)0, CatchRate.MinimumValue, GrowthRate.Fluctuating)]
  [InlineData(byte.MaxValue, CatchRate.MaximumValue, GrowthRate.Erratic)]
  public void Given_BoundaryProgression_When_SetProgression_Then_Changed(
    byte friendship,
    byte catchRate,
    GrowthRate growthRate)
  {
    PokemonSpecies species = new SpeciesBuilder().WithKey("pikachu").Build();
    species.ClearChanges();
    DateTime changedOn = new(2026, 4, 5, 6, 7, 8, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    species.SetProgression(new Friendship(friendship), new CatchRate(catchRate), growthRate, changedOn, userId);

    Assert.Equal(friendship, species.BaseFriendship.Value);
    Assert.Equal(catchRate, species.CatchRate.Value);
    Assert.Equal(growthRate, species.GrowthRate);
    Assert.Equal(changedOn, species.UpdatedOn);
    Assert.Equal(userId, species.UpdatedBy);
    SpeciesProgressionChanged changed = Assert.IsType<SpeciesProgressionChanged>(Assert.Single(species.Changes));
    Assert.Equal(friendship, changed.BaseFriendship.Value);
    Assert.Equal(catchRate, changed.CatchRate.Value);
    Assert.Equal(growthRate, changed.GrowthRate);
  }

  [Theory(DisplayName = "SetProgression: it should accept every defined growth rate.")]
  [InlineData(GrowthRate.Fluctuating)]
  [InlineData(GrowthRate.Slow)]
  [InlineData(GrowthRate.MediumSlow)]
  [InlineData(GrowthRate.MediumFast)]
  [InlineData(GrowthRate.Fast)]
  [InlineData(GrowthRate.Erratic)]
  public void Given_DefinedGrowthRate_When_SetProgression_Then_Stored(GrowthRate growthRate)
  {
    PokemonSpecies species = new SpeciesBuilder().WithKey("pikachu").Build();
    species.ClearChanges();

    species.SetProgression(new Friendship(70), new CatchRate(45), growthRate);

    Assert.Equal(growthRate, species.GrowthRate);
  }

  [Theory(DisplayName = "SetProgression: it should throw ArgumentOutOfRangeException when the growth rate is not defined.")]
  [InlineData((GrowthRate)(-4))]
  [InlineData((GrowthRate)3)]
  [InlineData((GrowthRate)99)]
  public void Given_UndefinedGrowthRate_When_SetProgression_Then_ArgumentOutOfRangeException(GrowthRate growthRate)
  {
    PokemonSpecies species = new SpeciesBuilder().WithKey("pikachu").Build();
    species.ClearChanges();

    ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(
      () => species.SetProgression(new Friendship(70), new CatchRate(45), growthRate));

    Assert.Equal("growthRate", exception.ParamName);
    Assert.Equal(GrowthRate.MediumFast, species.GrowthRate);
    Assert.False(species.HasChanges);
  }

  [Fact(DisplayName = "SetProgression: it should record a full snapshot when only one field changes.")]
  public void Given_PartialProgressionChange_When_SetProgression_Then_SnapshotRecorded()
  {
    PokemonSpecies species = new SpeciesBuilder()
      .WithKey("pikachu")
      .WithProgression(70, 190, GrowthRate.MediumFast)
      .Build();
    species.ClearChanges();

    species.SetProgression(new Friendship(70), new CatchRate(45), GrowthRate.MediumFast);

    SpeciesProgressionChanged changed = Assert.IsType<SpeciesProgressionChanged>(Assert.Single(species.Changes));
    Assert.Equal((byte)70, changed.BaseFriendship.Value);
    Assert.Equal((byte)45, changed.CatchRate.Value);
    Assert.Equal(GrowthRate.MediumFast, changed.GrowthRate);
    Assert.Equal((byte)70, species.BaseFriendship.Value);
    Assert.Equal((byte)45, species.CatchRate.Value);
    Assert.Equal(GrowthRate.MediumFast, species.GrowthRate);
  }

  [Fact(DisplayName = "SetRegionalNumber: it should store a regional number and record an event.")]
  public void Given_RegionInSameWorld_When_SetRegionalNumber_Then_Changed()
  {
    World world = new WorldBuilder().WithKey("kanto").Build();
    PokemonSpecies species = new SpeciesBuilder().WithWorld(world).WithKey("pikachu").WithNumber(25).Build();
    Region region = new RegionBuilder().WithWorld(world).WithKey("kanto").Build();
    species.ClearChanges();
    DateTime changedOn = new(2026, 4, 5, 6, 7, 8, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    species.SetRegionalNumber(region, new Number(25), changedOn, userId);

    Assert.Equal(25, species.RegionalNumbers[region.Id].Value);
    Assert.Equal(changedOn, species.UpdatedOn);
    Assert.Equal(userId, species.UpdatedBy);
    SpeciesRegionalNumberChanged changed = Assert.IsType<SpeciesRegionalNumberChanged>(Assert.Single(species.Changes));
    Assert.Equal(region.Id, changed.RegionId);
    Assert.Equal(25, changed.Number.Value);
  }

  [Fact(DisplayName = "SetRegionalNumber: it should accept a region identifier and the inclusive Pokédex bounds.")]
  public void Given_RegionId_When_SetRegionalNumberAtBounds_Then_Changed()
  {
    WorldId worldId = WorldId.NewId();
    PokemonSpecies species = new SpeciesBuilder().WithWorldId(worldId).WithKey("pikachu").Build();
    RegionId minRegion = RegionId.NewId(worldId);
    RegionId maxRegion = RegionId.NewId(worldId);
    species.ClearChanges();

    species.SetRegionalNumber(minRegion, new Number(Number.MinimumValue));
    species.SetRegionalNumber(maxRegion, new Number(Number.MaximumValue));

    Assert.Equal(Number.MinimumValue, species.RegionalNumbers[minRegion].Value);
    Assert.Equal(Number.MaximumValue, species.RegionalNumbers[maxRegion].Value);
    Assert.Equal(2, species.RegionalNumbers.Count);
  }

  [Fact(DisplayName = "SetRegionalNumber: it should ignore a value that is unchanged, including an equivalent region identifier.")]
  public void Given_SameRegionalNumber_When_SetRegionalNumber_Then_Ignored()
  {
    WorldId worldId = WorldId.NewId();
    PokemonSpecies species = new SpeciesBuilder().WithWorldId(worldId).WithKey("pikachu").Build();
    Region region = new RegionBuilder().WithWorldId(worldId).WithKey("kanto").Build();
    species.SetRegionalNumber(region.Id, new Number(25));
    species.ClearChanges();

    species.SetRegionalNumber(new RegionId(region.Id.Value), new Number(25));

    Assert.False(species.HasChanges);
    Assert.Equal(25, species.RegionalNumbers[region.Id].Value);
    Assert.Equal(2, species.Version);
  }

  [Fact(DisplayName = "SetRegionalNumber: it should replace an existing regional number and keep other regions.")]
  public void Given_ExistingRegionalNumber_When_SetRegionalNumber_Then_Replaced()
  {
    WorldId worldId = WorldId.NewId();
    PokemonSpecies species = new SpeciesBuilder().WithWorldId(worldId).WithKey("pikachu").Build();
    Region kanto = new RegionBuilder().WithWorldId(worldId).WithKey("kanto").Build();
    Region johto = new RegionBuilder().WithWorldId(worldId).WithKey("johto").Build();
    species.SetRegionalNumber(kanto, new Number(25));
    species.SetRegionalNumber(johto, new Number(22));
    species.ClearChanges();

    species.SetRegionalNumber(kanto.Id, new Number(26));

    Assert.Equal(26, species.RegionalNumbers[kanto.Id].Value);
    Assert.Equal(22, species.RegionalNumbers[johto.Id].Value);
    SpeciesRegionalNumberChanged changed = Assert.IsType<SpeciesRegionalNumberChanged>(Assert.Single(species.Changes));
    Assert.Equal(kanto.Id, changed.RegionId);
    Assert.Equal(26, changed.Number.Value);
  }

  [Fact(DisplayName = "SetRegionalNumber: it should throw WorldMismatchException when the region belongs to another world.")]
  public void Given_RegionInAnotherWorld_When_SetRegionalNumber_Then_WorldMismatchException()
  {
    PokemonSpecies species = new SpeciesBuilder().WithKey("pikachu").Build();
    Region region = new RegionBuilder().WithKey("alola").Build();
    species.ClearChanges();

    WorldMismatchException exception = Assert.Throws<WorldMismatchException>(
      () => species.SetRegionalNumber(region.Id, new Number(25)));

    Assert.Equal("The entities do not belong to the same world.", exception.Message);
    Assert.Equal(species.WorldId, exception.Data["SourceWorldId"]);
    Assert.Equal(PokemonSpecies.EntityType, exception.Data["SourceEntityType"]);
    Assert.Equal(species.EntityId, exception.Data["SourceEntityId"]);
    Assert.Equal(region.WorldId, exception.Data["TargetWorldId"]);
    Assert.Equal(Region.EntityType, exception.Data["TargetEntityType"]);
    Assert.Equal(region.EntityId, exception.Data["TargetEntityId"]);
    Assert.Equal("regionId", exception.Data["ParamName"]);
    Assert.Empty(species.RegionalNumbers);
    Assert.False(species.HasChanges);
  }

  [Fact(DisplayName = "SetRegionalNumber: it should throw when the species has not been initialized.")]
  public void Given_Uninitialized_When_SetRegionalNumber_Then_ArgumentException()
  {
    PokemonSpecies species = new();
    RegionId regionId = RegionId.NewId(WorldId.NewId());

    Assert.Throws<ArgumentException>(() => species.SetRegionalNumber(regionId, new Number(1)));
  }

  [Fact(DisplayName = "RemoveRegionalNumber: it should remove a stored regional number and record an event.")]
  public void Given_RegionalNumber_When_RemoveRegionalNumber_Then_Removed()
  {
    WorldId worldId = WorldId.NewId();
    PokemonSpecies species = new SpeciesBuilder().WithWorldId(worldId).WithKey("pikachu").Build();
    Region kanto = new RegionBuilder().WithWorldId(worldId).WithKey("kanto").Build();
    Region johto = new RegionBuilder().WithWorldId(worldId).WithKey("johto").Build();
    species.SetRegionalNumber(kanto, new Number(25));
    species.SetRegionalNumber(johto, new Number(22));
    species.ClearChanges();
    DateTime removedOn = new(2026, 6, 7, 8, 9, 10, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    species.RemoveRegionalNumber(kanto, removedOn, userId);

    Assert.False(species.RegionalNumbers.ContainsKey(kanto.Id));
    Assert.Equal(22, species.RegionalNumbers[johto.Id].Value);
    Assert.Equal(removedOn, species.UpdatedOn);
    Assert.Equal(userId, species.UpdatedBy);
    SpeciesRegionalNumberRemoved removed = Assert.IsType<SpeciesRegionalNumberRemoved>(Assert.Single(species.Changes));
    Assert.Equal(kanto.Id, removed.RegionId);
  }

  [Fact(DisplayName = "RemoveRegionalNumber: it should ignore a region that has no regional number.")]
  public void Given_MissingRegionalNumber_When_RemoveRegionalNumber_Then_Ignored()
  {
    WorldId worldId = WorldId.NewId();
    PokemonSpecies species = new SpeciesBuilder().WithWorldId(worldId).WithKey("pikachu").Build();
    RegionId regionId = RegionId.NewId(worldId);
    species.ClearChanges();

    species.RemoveRegionalNumber(regionId, null);

    Assert.False(species.HasChanges);
    Assert.Empty(species.RegionalNumbers);
    Assert.Equal(1, species.Version);
  }

  [Fact(DisplayName = "RemoveRegionalNumber: it should throw WorldMismatchException when the region belongs to another world.")]
  public void Given_RegionInAnotherWorld_When_RemoveRegionalNumber_Then_WorldMismatchException()
  {
    PokemonSpecies species = new SpeciesBuilder().WithKey("pikachu").Build();
    Region region = new RegionBuilder().WithKey("alola").Build();
    species.ClearChanges();

    WorldMismatchException exception = Assert.Throws<WorldMismatchException>(
      () => species.RemoveRegionalNumber(region, null));

    Assert.Equal(species.WorldId, exception.Data["SourceWorldId"]);
    Assert.Equal(region.WorldId, exception.Data["TargetWorldId"]);
    Assert.Equal("regionId", exception.Data["ParamName"]);
    Assert.False(species.HasChanges);
  }

  [Fact(DisplayName = "RegionalNumbers: it should expose a read-only map keyed by region.")]
  public void Given_RegionalNumbers_When_MutatingView_Then_NotSupportedException()
  {
    WorldId worldId = WorldId.NewId();
    PokemonSpecies species = new SpeciesBuilder().WithWorldId(worldId).WithKey("pikachu").Build();
    RegionId regionId = RegionId.NewId(worldId);
    species.SetRegionalNumber(regionId, new Number(25));

    IDictionary<RegionId, Number> view = Assert.IsAssignableFrom<IDictionary<RegionId, Number>>(species.RegionalNumbers);

    Assert.Throws<NotSupportedException>(() => view[regionId] = new Number(1));
    Assert.Equal(25, species.RegionalNumbers[regionId].Value);
  }

  [Fact(DisplayName = "FindRegionalNumber: it should return a stored number from a region or its identifier.")]
  public void Given_RegionalNumber_When_FindRegionalNumber_Then_Returned()
  {
    WorldId worldId = WorldId.NewId();
    PokemonSpecies species = new SpeciesBuilder().WithWorldId(worldId).WithKey("pikachu").Build();
    Region region = new RegionBuilder().WithWorldId(worldId).WithKey("kanto").Build();
    species.SetRegionalNumber(region, new Number(25));

    Assert.Equal(25, species.FindRegionalNumber(region).Value);
    Assert.Equal(25, species.FindRegionalNumber(new RegionId(region.Id.Value)).Value);
    Assert.True(species.HasRegionalNumber(region));
    Assert.True(species.HasRegionalNumber(region.Id));
    Assert.Equal(25, species.TryGetRegionalNumber(region)?.Value);
    Assert.Equal(25, species.TryGetRegionalNumber(region.Id)?.Value);
  }

  [Fact(DisplayName = "FindRegionalNumber: it should throw when the region has no stored number.")]
  public void Given_MissingRegionalNumber_When_FindRegionalNumber_Then_InvalidOperationException()
  {
    WorldId worldId = WorldId.NewId();
    PokemonSpecies species = new SpeciesBuilder().WithWorldId(worldId).WithKey("pikachu").Build();
    RegionId regionId = RegionId.NewId(worldId);

    InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => species.FindRegionalNumber(regionId));

    Assert.Contains(regionId.ToString(), exception.Message);
    Assert.False(species.HasRegionalNumber(regionId));
    Assert.Null(species.TryGetRegionalNumber(regionId));
  }

  [Fact(DisplayName = "HasRegionalNumber: it should throw WorldMismatchException when the region belongs to another world.")]
  public void Given_RegionInAnotherWorld_When_HasRegionalNumber_Then_WorldMismatchException()
  {
    PokemonSpecies species = new SpeciesBuilder().WithKey("pikachu").Build();
    Region region = new RegionBuilder().WithKey("alola").Build();

    WorldMismatchException exception = Assert.Throws<WorldMismatchException>(() => species.HasRegionalNumber(region));

    Assert.Equal(species.WorldId, exception.Data["SourceWorldId"]);
    Assert.Equal(region.WorldId, exception.Data["TargetWorldId"]);
    Assert.Equal("regionId", exception.Data["ParamName"]);
  }

  [Fact(DisplayName = "TryGetRegionalNumber: it should throw WorldMismatchException when the region belongs to another world.")]
  public void Given_RegionInAnotherWorld_When_TryGetRegionalNumber_Then_WorldMismatchException()
  {
    PokemonSpecies species = new SpeciesBuilder().WithKey("pikachu").Build();
    RegionId regionId = RegionId.NewId(WorldId.NewId());

    WorldMismatchException exception = Assert.Throws<WorldMismatchException>(() => species.TryGetRegionalNumber(regionId));

    Assert.Equal(species.WorldId, exception.Data["SourceWorldId"]);
    Assert.Equal(regionId.WorldId, exception.Data["TargetWorldId"]);
    Assert.Equal("regionId", exception.Data["ParamName"]);
  }

  [Fact(DisplayName = "FindRegionalNumber: it should throw WorldMismatchException when the region belongs to another world.")]
  public void Given_RegionInAnotherWorld_When_FindRegionalNumber_Then_WorldMismatchException()
  {
    PokemonSpecies species = new SpeciesBuilder().WithKey("pikachu").Build();
    RegionId regionId = RegionId.NewId(WorldId.NewId());

    WorldMismatchException exception = Assert.Throws<WorldMismatchException>(() => species.FindRegionalNumber(regionId));

    Assert.Equal("regionId", exception.Data["ParamName"]);
  }

  [Fact(DisplayName = "Rename: it should ignore a value that is unchanged, including an already empty name.")]
  public void Given_SameName_When_Rename_Then_Ignored()
  {
    PokemonSpecies species = new SpeciesBuilder().WithKey("pikachu").Build();
    species.ClearChanges();

    species.Rename(null);
    Assert.False(species.HasChanges);
    Assert.Null(species.Name);

    species.Rename(new Name("Pikachu"));
    species.ClearChanges();
    species.Rename(new Name("  Pikachu  "));

    Assert.False(species.HasChanges);
    Assert.Equal("Pikachu", species.Name?.Value);
    Assert.Equal(2, species.Version);
  }

  [Fact(DisplayName = "Rename: it should set, replace and clear the name and record an event.")]
  public void Given_NewName_When_Rename_Then_Changed()
  {
    PokemonSpecies species = new SpeciesBuilder().WithKey("pikachu").Build();
    species.ClearChanges();
    DateTime renamedOn = new(2026, 5, 6, 7, 8, 9, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    species.Rename(new Name("Pikachu"), renamedOn, userId);

    Assert.Equal("Pikachu", species.Name?.Value);
    Assert.Equal(2, species.Version);
    Assert.Equal(renamedOn, species.UpdatedOn);
    Assert.Equal(userId, species.UpdatedBy);
    SpeciesRenamed renamed = Assert.IsType<SpeciesRenamed>(Assert.Single(species.Changes));
    Assert.Equal("Pikachu", renamed.Name?.Value);

    species.ClearChanges();
    species.Rename(new Name("Raichu"));

    Assert.Equal("Raichu", species.Name?.Value);
    SpeciesRenamed replaced = Assert.IsType<SpeciesRenamed>(Assert.Single(species.Changes));
    Assert.Equal("Raichu", replaced.Name?.Value);

    species.ClearChanges();
    species.Rename(null);

    Assert.Null(species.Name);
    SpeciesRenamed cleared = Assert.IsType<SpeciesRenamed>(Assert.Single(species.Changes));
    Assert.Null(cleared.Name);
  }

  [Fact(DisplayName = "Describe: it should ignore a value that is unchanged, including an already empty description.")]
  public void Given_SameDescription_When_Describe_Then_Ignored()
  {
    PokemonSpecies species = new SpeciesBuilder().WithKey("pikachu").Build();
    species.ClearChanges();

    species.Describe(null);
    Assert.False(species.HasChanges);
    Assert.Null(species.Description);

    species.Describe(new Description("Mouse Pokémon."));
    species.ClearChanges();
    species.Describe(new Description("  Mouse Pokémon.  "));

    Assert.False(species.HasChanges);
    Assert.Equal("Mouse Pokémon.", species.Description?.Value);
    Assert.Equal(2, species.Version);
  }

  [Fact(DisplayName = "Describe: it should set, replace and clear the description and record an event.")]
  public void Given_NewDescription_When_Describe_Then_Changed()
  {
    PokemonSpecies species = new SpeciesBuilder().WithKey("pikachu").Build();
    species.ClearChanges();
    DateTime describedOn = new(2026, 5, 6, 7, 8, 9, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    species.Describe(new Description("Mouse Pokémon."), describedOn, userId);

    Assert.Equal("Mouse Pokémon.", species.Description?.Value);
    Assert.Equal(2, species.Version);
    Assert.Equal(describedOn, species.UpdatedOn);
    Assert.Equal(userId, species.UpdatedBy);
    SpeciesDescribed described = Assert.IsType<SpeciesDescribed>(Assert.Single(species.Changes));
    Assert.Equal("Mouse Pokémon.", described.Description?.Value);

    species.ClearChanges();
    species.Describe(new Description("Electric Mouse Pokémon."));

    Assert.Equal("Electric Mouse Pokémon.", species.Description?.Value);
    SpeciesDescribed replaced = Assert.IsType<SpeciesDescribed>(Assert.Single(species.Changes));
    Assert.Equal("Electric Mouse Pokémon.", replaced.Description?.Value);

    species.ClearChanges();
    species.Describe(null);

    Assert.Null(species.Description);
    SpeciesDescribed cleared = Assert.IsType<SpeciesDescribed>(Assert.Single(species.Changes));
    Assert.Null(cleared.Description);
  }

  [Fact(DisplayName = "Delete: it should delete the species and ignore a second deletion.")]
  public void Given_Species_When_Delete_Then_DeletedOnce()
  {
    PokemonSpecies species = new SpeciesBuilder().WithKey("pikachu").Build();
    species.ClearChanges();
    DateTime deletedOn = new(2026, 6, 7, 8, 9, 10, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    species.Delete(deletedOn, userId);

    Assert.True(species.IsDeleted);
    Assert.Equal(deletedOn, species.UpdatedOn);
    Assert.Equal(userId, species.UpdatedBy);
    Assert.IsType<SpeciesDeleted>(Assert.Single(species.Changes));

    species.ClearChanges();
    species.Delete();
    Assert.Empty(species.Changes);
    Assert.True(species.IsDeleted);
  }

  [Fact(DisplayName = "LoadFromChanges: it should restore a species from its event history.")]
  public void Given_History_When_LoadFromChanges_Then_StateRestored()
  {
    WorldId worldId = WorldId.NewId();
    Region kanto = new RegionBuilder().WithWorldId(worldId).WithKey("kanto").Build();
    Region johto = new RegionBuilder().WithWorldId(worldId).WithKey("johto").Build();
    PokemonSpecies original = new SpeciesBuilder()
      .WithWorldId(worldId)
      .WithNumber(172)
      .WithCategory(SpeciesCategory.Baby)
      .WithKey("pichu")
      .Build();
    original.Rename(new Name("Pichu"));
    original.Describe(new Description("Tiny Mouse Pokémon."));
    original.SetBreeding(new SpeciesEggs(EggGroup.NoEggsDiscovered));
    original.SetProgression(new Friendship(70), new CatchRate(190), GrowthRate.MediumFast);
    original.SetKey(new Key("pikachu"));
    original.SetBreeding(new SpeciesEggs(EggGroup.Field, EggGroup.Fairy, 10));
    original.SetProgression(new Friendship(70), new CatchRate(190), GrowthRate.MediumFast);
    original.SetRegionalNumber(kanto, new Number(25));
    original.SetRegionalNumber(johto, new Number(22));
    original.SetRegionalNumber(kanto.Id, new Number(26));
    original.RemoveRegionalNumber(johto.Id, null);
    original.Delete();

    PokemonSpecies restored = new();
    restored.LoadFromChanges(original.Id.StreamId, original.Changes);

    Assert.Equal(original.Id, restored.Id);
    Assert.Equal(original.WorldId, restored.WorldId);
    Assert.Equal(172, restored.Number.Value);
    Assert.Equal(SpeciesCategory.Baby, restored.Category);
    Assert.Equal("pikachu", restored.Key.Value);
    Assert.Equal("Pichu", restored.Name?.Value);
    Assert.Equal("Tiny Mouse Pokémon.", restored.Description?.Value);
    Assert.Equal(EggGroup.Field, restored.Eggs.PrimaryGroup);
    Assert.Equal(EggGroup.Fairy, restored.Eggs.SecondaryGroup);
    Assert.Equal((byte)10, restored.Eggs.Cycles);
    Assert.Equal((byte)70, restored.BaseFriendship.Value);
    Assert.Equal((byte)190, restored.CatchRate.Value);
    Assert.Equal(GrowthRate.MediumFast, restored.GrowthRate);
    Assert.Equal(26, restored.RegionalNumbers[kanto.Id].Value);
    Assert.False(restored.RegionalNumbers.ContainsKey(johto.Id));
    Assert.Single(restored.RegionalNumbers);
    Assert.True(restored.IsDeleted);
    Assert.Equal(original.Version, restored.Version);
    Assert.False(restored.HasChanges);
  }

  [Fact(DisplayName = "Equals/GetHashCode/ToString: it should compare by identifier and prefer the name.")]
  public void Given_SameId_When_Equals_Then_True()
  {
    WorldId worldId = WorldId.NewId();
    Guid id = _faker.Random.Guid();
    PokemonSpecies left = new SpeciesBuilder().WithWorldId(worldId).WithId(id).WithKey("left").Build();
    PokemonSpecies right = new SpeciesBuilder().WithWorldId(worldId).WithId(id).WithKey("right").Build();
    left.Rename(new Name("Left Species"));

    Assert.True(left.Equals(right));
    Assert.Equal(left.GetHashCode(), right.GetHashCode());
    Assert.StartsWith("Left Species | ", left.ToString());
    Assert.Contains(left.Id.ToString(), left.ToString());
    Assert.StartsWith("right | ", right.ToString());
    Assert.False(left.Equals(new SpeciesBuilder().WithWorldId(worldId).Build()));
    Assert.False(left.Equals(new SpeciesBuilder().WithId(id).Build()));
    Assert.False(left.Equals(null));
  }
}
