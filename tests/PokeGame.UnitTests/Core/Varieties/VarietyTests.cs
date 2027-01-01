using Bogus;
using PokeGame.Builders;
using PokeGame.Core.Species;
using PokeGame.Core.Varieties.Events;
using PokeGame.Core.Worlds;

namespace PokeGame.Core.Varieties;

[Trait(Traits.Category, Categories.Unit)]
public class VarietyTests
{
  private readonly Faker _faker = new();

  [Fact(DisplayName = "It should construct a variety from its id, species identifier and key.")]
  public void Given_SpeciesId_When_ctor_Then_Variety()
  {
    World world = new WorldBuilder().WithKey("kanto").Build();
    PokemonSpecies species = new SpeciesBuilder().WithWorld(world).WithKey("pikachu").WithNumber(25).Build();
    VarietyId id = VarietyId.NewId(world.Id);
    DateTime createdOn = new(2026, 2, 3, 4, 5, 6, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    Variety variety = new(id, species.Id, new Key("  pikachu  "), createdOn, userId);

    Assert.Equal(id, variety.Id);
    Assert.Equal(world.Id, variety.WorldId);
    Assert.Equal(id.EntityId, variety.EntityId);
    Assert.Equal(species.Id, variety.SpeciesId);
    Assert.False(variety.IsDefault);
    Assert.Equal("pikachu", variety.Key.Value);
    Assert.Null(variety.Name);
    Assert.Null(variety.Description);
    Assert.False(variety.CanChangeForm);
    Assert.Null(variety.GenderRatio);
    Assert.Null(variety.Genus);
    Assert.Equal(1, variety.Version);
    Assert.Equal(createdOn, variety.CreatedOn);
    Assert.Equal(userId, variety.CreatedBy);
    Assert.False(variety.IsDeleted);

    EntityKey entity = variety.GetEntityKey();
    Assert.Equal(Variety.EntityType, entity.Type);
    Assert.Equal(id.EntityId, entity.Id);
    Assert.Equal(world.Id, entity.WorldId);

    VarietyCreated created = Assert.IsType<VarietyCreated>(Assert.Single(variety.Changes));
    Assert.Equal(species.Id, created.SpeciesId);
    Assert.Equal("pikachu", created.Key.Value);
  }

  [Fact(DisplayName = "It should construct a variety from a species in the same world.")]
  public void Given_Species_When_ctor_Then_SpeciesStored()
  {
    World world = new WorldBuilder().WithKey("kanto").Build();
    PokemonSpecies species = new SpeciesBuilder().WithWorld(world).WithKey("pikachu").Build();
    VarietyId id = VarietyId.NewId(world.Id);

    Variety variety = new(id, species, new Key("pikachu-gmax"));

    Assert.Equal(species.Id, variety.SpeciesId);
    Assert.Equal("pikachu-gmax", variety.Key.Value);
    VarietyCreated created = Assert.IsType<VarietyCreated>(Assert.Single(variety.Changes));
    Assert.Equal(species.Id, created.SpeciesId);
  }

  [Fact(DisplayName = "It should generate an identifier and leave the actor empty when none is supplied.")]
  public void Given_Defaults_When_ctor_Then_GeneratedIdAndEmptyActor()
  {
    Variety variety = new VarietyBuilder().WithKey("defaults").Build();

    Assert.NotEqual(Guid.Empty, variety.EntityId);
    Assert.Equal("defaults", variety.Key.Value);
    Assert.Equal(variety.WorldId, variety.GetEntityKey().WorldId);
    Assert.Equal(variety.WorldId, variety.SpeciesId.WorldId);
    Assert.Null(variety.CreatedBy);
  }

  [Fact(DisplayName = "It should throw WorldMismatchException when the species identifier belongs to another world.")]
  public void Given_SpeciesIdInAnotherWorld_When_ctor_Then_WorldMismatchException()
  {
    VarietyId id = VarietyId.NewId(WorldId.NewId());
    SpeciesId speciesId = SpeciesId.NewId(WorldId.NewId());

    WorldMismatchException exception = Assert.Throws<WorldMismatchException>(
      () => new Variety(id, speciesId, new Key("pikachu")));

    Assert.Equal("The entities do not belong to the same world.", exception.Message);
    Assert.Equal(id.WorldId, exception.Data["SourceWorldId"]);
    Assert.Equal(Variety.EntityType, exception.Data["SourceEntityType"]);
    Assert.Equal(id.EntityId, exception.Data["SourceEntityId"]);
    Assert.Equal(speciesId.WorldId, exception.Data["TargetWorldId"]);
    Assert.Equal(PokemonSpecies.EntityType, exception.Data["TargetEntityType"]);
    Assert.Equal(speciesId.EntityId, exception.Data["TargetEntityId"]);
    Assert.Equal("speciesId", exception.Data["ParamName"]);
  }

  [Fact(DisplayName = "It should throw WorldMismatchException when the species belongs to another world.")]
  public void Given_SpeciesInAnotherWorld_When_ctor_Then_WorldMismatchException()
  {
    VarietyId id = VarietyId.NewId(WorldId.NewId());
    PokemonSpecies species = new SpeciesBuilder().WithKey("pikachu").Build();

    WorldMismatchException exception = Assert.Throws<WorldMismatchException>(
      () => new Variety(id, species, new Key("pikachu")));

    Assert.Equal(id.WorldId, exception.Data["SourceWorldId"]);
    Assert.Equal(species.WorldId, exception.Data["TargetWorldId"]);
    Assert.Equal("speciesId", exception.Data["ParamName"]);
  }

  [Fact(DisplayName = "It should throw when reading the species identifier before initialization.")]
  public void Given_Uninitialized_When_AccessingSpeciesId_Then_InvalidOperationException()
  {
    Variety variety = new();

    Assert.Throws<InvalidOperationException>(() => variety.SpeciesId);
  }

  [Fact(DisplayName = "It should throw when reading the key before initialization.")]
  public void Given_Uninitialized_When_AccessingKey_Then_InvalidOperationException()
  {
    Variety variety = new();

    Assert.Throws<InvalidOperationException>(() => variety.Key);
  }

  [Fact(DisplayName = "It should throw when reading the identifier before initialization.")]
  public void Given_Uninitialized_When_AccessingId_Then_ArgumentException()
  {
    Variety variety = new();

    Assert.Throws<ArgumentException>(() => variety.Id);
  }

  [Fact(DisplayName = "SetKey: it should ignore a value that is unchanged.")]
  public void Given_SameKey_When_SetKey_Then_Ignored()
  {
    Variety variety = new VarietyBuilder().WithKey("pikachu").Build();
    variety.ClearChanges();

    variety.SetKey(new Key("  pikachu  "));

    Assert.False(variety.HasChanges);
    Assert.Equal("pikachu", variety.Key.Value);
    Assert.Equal(1, variety.Version);
  }

  [Fact(DisplayName = "SetKey: it should change the key and record an event.")]
  public void Given_NewKey_When_SetKey_Then_Changed()
  {
    Variety variety = new VarietyBuilder().WithKey("pikachu").Build();
    variety.ClearChanges();
    DateTime changedOn = new(2026, 4, 5, 6, 7, 8, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    variety.SetKey(new Key("raichu"), changedOn, userId);

    Assert.Equal("raichu", variety.Key.Value);
    Assert.Equal(2, variety.Version);
    Assert.Equal(changedOn, variety.UpdatedOn);
    Assert.Equal(userId, variety.UpdatedBy);
    VarietyKeyChanged changed = Assert.IsType<VarietyKeyChanged>(Assert.Single(variety.Changes));
    Assert.Equal("raichu", changed.Key.Value);
  }

  [Fact(DisplayName = "SetKey: it should throw when the variety has not been initialized.")]
  public void Given_Uninitialized_When_SetKey_Then_InvalidOperationException()
  {
    Variety variety = new();

    Assert.Throws<InvalidOperationException>(() => variety.SetKey(new Key("pikachu")));
  }

  [Fact(DisplayName = "Rename: it should ignore a value that is unchanged, including an already empty name.")]
  public void Given_SameName_When_Rename_Then_Ignored()
  {
    Variety variety = new VarietyBuilder().WithKey("pikachu").Build();
    variety.ClearChanges();

    variety.Rename(null);
    Assert.False(variety.HasChanges);
    Assert.Null(variety.Name);

    variety.Rename(new Name("Pikachu"));
    variety.ClearChanges();
    variety.Rename(new Name("  Pikachu  "));

    Assert.False(variety.HasChanges);
    Assert.Equal("Pikachu", variety.Name?.Value);
    Assert.Equal(2, variety.Version);
  }

  [Fact(DisplayName = "Rename: it should set, replace and clear the name and record an event.")]
  public void Given_NewName_When_Rename_Then_Changed()
  {
    Variety variety = new VarietyBuilder().WithKey("pikachu").Build();
    variety.ClearChanges();
    DateTime renamedOn = new(2026, 5, 6, 7, 8, 9, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    variety.Rename(new Name("Pikachu"), renamedOn, userId);

    Assert.Equal("Pikachu", variety.Name?.Value);
    Assert.Equal(2, variety.Version);
    Assert.Equal(renamedOn, variety.UpdatedOn);
    Assert.Equal(userId, variety.UpdatedBy);
    VarietyRenamed renamed = Assert.IsType<VarietyRenamed>(Assert.Single(variety.Changes));
    Assert.Equal("Pikachu", renamed.Name?.Value);

    variety.ClearChanges();
    variety.Rename(new Name("Raichu"));

    Assert.Equal("Raichu", variety.Name?.Value);
    VarietyRenamed replaced = Assert.IsType<VarietyRenamed>(Assert.Single(variety.Changes));
    Assert.Equal("Raichu", replaced.Name?.Value);

    variety.ClearChanges();
    variety.Rename(null);

    Assert.Null(variety.Name);
    VarietyRenamed cleared = Assert.IsType<VarietyRenamed>(Assert.Single(variety.Changes));
    Assert.Null(cleared.Name);
  }

  [Fact(DisplayName = "Describe: it should ignore a value that is unchanged, including an already empty description.")]
  public void Given_SameDescription_When_Describe_Then_Ignored()
  {
    Variety variety = new VarietyBuilder().WithKey("pikachu").Build();
    variety.ClearChanges();

    variety.Describe(null);
    Assert.False(variety.HasChanges);
    Assert.Null(variety.Description);

    variety.Describe(new Description("A Mouse Pokémon."));
    variety.ClearChanges();
    variety.Describe(new Description("  A Mouse Pokémon.  "));

    Assert.False(variety.HasChanges);
    Assert.Equal("A Mouse Pokémon.", variety.Description?.Value);
    Assert.Equal(2, variety.Version);
  }

  [Fact(DisplayName = "Describe: it should set, replace and clear the description and record an event.")]
  public void Given_NewDescription_When_Describe_Then_Changed()
  {
    Variety variety = new VarietyBuilder().WithKey("pikachu").Build();
    variety.ClearChanges();
    DateTime describedOn = new(2026, 5, 6, 7, 8, 9, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    variety.Describe(new Description("A Mouse Pokémon."), describedOn, userId);

    Assert.Equal("A Mouse Pokémon.", variety.Description?.Value);
    Assert.Equal(2, variety.Version);
    Assert.Equal(describedOn, variety.UpdatedOn);
    Assert.Equal(userId, variety.UpdatedBy);
    VarietyDescribed described = Assert.IsType<VarietyDescribed>(Assert.Single(variety.Changes));
    Assert.Equal("A Mouse Pokémon.", described.Description?.Value);

    variety.ClearChanges();
    variety.Describe(new Description("Updated variety."));

    Assert.Equal("Updated variety.", variety.Description?.Value);
    VarietyDescribed replaced = Assert.IsType<VarietyDescribed>(Assert.Single(variety.Changes));
    Assert.Equal("Updated variety.", replaced.Description?.Value);

    variety.ClearChanges();
    variety.Describe(null);

    Assert.Null(variety.Description);
    VarietyDescribed cleared = Assert.IsType<VarietyDescribed>(Assert.Single(variety.Changes));
    Assert.Null(cleared.Description);
  }

  [Fact(DisplayName = "SetDefault: it should ignore a value that is unchanged, including the initial false flag.")]
  public void Given_SameDefault_When_SetDefault_Then_Ignored()
  {
    Variety variety = new VarietyBuilder().WithKey("pikachu").Build();
    variety.ClearChanges();

    variety.SetDefault(false);
    Assert.False(variety.HasChanges);
    Assert.False(variety.IsDefault);

    variety.SetDefault();
    variety.ClearChanges();
    variety.SetDefault(true);

    Assert.False(variety.HasChanges);
    Assert.True(variety.IsDefault);
    Assert.Equal(2, variety.Version);
  }

  [Fact(DisplayName = "SetDefault: it should mark the variety as default and allow clearing the flag.")]
  public void Given_Variety_When_SetDefault_Then_Changed()
  {
    Variety variety = new VarietyBuilder().WithKey("pikachu").Build();
    variety.ClearChanges();
    DateTime changedOn = new(2026, 4, 5, 6, 7, 8, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    variety.SetDefault(changedOn: changedOn, userId: userId);

    Assert.True(variety.IsDefault);
    Assert.Equal(2, variety.Version);
    Assert.Equal(changedOn, variety.UpdatedOn);
    Assert.Equal(userId, variety.UpdatedBy);
    VarietyDefaultChanged marked = Assert.IsType<VarietyDefaultChanged>(Assert.Single(variety.Changes));
    Assert.True(marked.IsDefault);

    variety.ClearChanges();
    variety.SetDefault(false);

    Assert.False(variety.IsDefault);
    VarietyDefaultChanged cleared = Assert.IsType<VarietyDefaultChanged>(Assert.Single(variety.Changes));
    Assert.False(cleared.IsDefault);
  }

  [Fact(DisplayName = "SetTraits: it should ignore a value that is unchanged, including already empty traits.")]
  public void Given_SameTraits_When_SetTraits_Then_Ignored()
  {
    Variety variety = new VarietyBuilder().WithKey("pikachu").Build();
    variety.ClearChanges();

    variety.SetTraits(false, null, null);
    Assert.False(variety.HasChanges);
    Assert.False(variety.CanChangeForm);
    Assert.Null(variety.GenderRatio);
    Assert.Null(variety.Genus);

    variety.SetTraits(true, new GenderRatio(4), new Genus("Mouse"));
    variety.ClearChanges();
    variety.SetTraits(true, new GenderRatio(4), new Genus("  Mouse  "));

    Assert.False(variety.HasChanges);
    Assert.True(variety.CanChangeForm);
    Assert.Equal((byte)4, variety.GenderRatio?.Value);
    Assert.Equal("Mouse", variety.Genus?.Value);
    Assert.Equal(2, variety.Version);
  }

  [Theory(DisplayName = "SetTraits: it should store gender ratios at the inclusive bounds.")]
  [InlineData(GenderRatio.AllMale)]
  [InlineData(GenderRatio.AllFemale)]
  public void Given_BoundaryGenderRatio_When_SetTraits_Then_Changed(byte value)
  {
    Variety variety = new VarietyBuilder().WithKey("pikachu").Build();
    variety.ClearChanges();

    variety.SetTraits(false, new GenderRatio(value), new Genus("Mouse"));

    Assert.Equal(value, variety.GenderRatio?.Value);
    VarietyTraitsChanged changed = Assert.IsType<VarietyTraitsChanged>(Assert.Single(variety.Changes));
    Assert.Equal(value, changed.GenderRatio?.Value);
  }

  [Fact(DisplayName = "SetTraits: it should set, replace and clear the traits and record an event.")]
  public void Given_NewTraits_When_SetTraits_Then_Changed()
  {
    Variety variety = new VarietyBuilder().WithKey("pikachu").Build();
    variety.ClearChanges();
    DateTime changedOn = new(2026, 5, 6, 7, 8, 9, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    variety.SetTraits(true, new GenderRatio(4), new Genus("Mouse"), changedOn, userId);

    Assert.True(variety.CanChangeForm);
    Assert.Equal((byte)4, variety.GenderRatio?.Value);
    Assert.Equal("Mouse", variety.Genus?.Value);
    Assert.Equal(2, variety.Version);
    Assert.Equal(changedOn, variety.UpdatedOn);
    Assert.Equal(userId, variety.UpdatedBy);
    VarietyTraitsChanged changed = Assert.IsType<VarietyTraitsChanged>(Assert.Single(variety.Changes));
    Assert.True(changed.CanChangeForm);
    Assert.Equal((byte)4, changed.GenderRatio?.Value);
    Assert.Equal("Mouse", changed.Genus?.Value);

    variety.ClearChanges();
    variety.SetTraits(false, new GenderRatio(GenderRatio.AllFemale), new Genus("Seed"));

    Assert.False(variety.CanChangeForm);
    Assert.Equal(GenderRatio.AllFemale, variety.GenderRatio?.Value);
    Assert.Equal("Seed", variety.Genus?.Value);
    VarietyTraitsChanged replaced = Assert.IsType<VarietyTraitsChanged>(Assert.Single(variety.Changes));
    Assert.False(replaced.CanChangeForm);
    Assert.Equal(GenderRatio.AllFemale, replaced.GenderRatio?.Value);
    Assert.Equal("Seed", replaced.Genus?.Value);

    variety.ClearChanges();
    variety.SetTraits(false, null, null);

    Assert.Null(variety.GenderRatio);
    Assert.Null(variety.Genus);
    VarietyTraitsChanged cleared = Assert.IsType<VarietyTraitsChanged>(Assert.Single(variety.Changes));
    Assert.Null(cleared.GenderRatio);
    Assert.Null(cleared.Genus);
  }

  [Fact(DisplayName = "SetTraits: it should record a full snapshot when only one field changes.")]
  public void Given_PartialTraitsChange_When_SetTraits_Then_SnapshotRecorded()
  {
    Variety variety = new VarietyBuilder()
      .WithKey("pikachu")
      .WithTraits(true, 4, "Mouse")
      .Build();
    variety.ClearChanges();

    variety.SetTraits(true, new GenderRatio(4), new Genus("Rodent"));

    VarietyTraitsChanged changed = Assert.IsType<VarietyTraitsChanged>(Assert.Single(variety.Changes));
    Assert.True(changed.CanChangeForm);
    Assert.Equal((byte)4, changed.GenderRatio?.Value);
    Assert.Equal("Rodent", changed.Genus?.Value);
    Assert.True(variety.CanChangeForm);
    Assert.Equal((byte)4, variety.GenderRatio?.Value);
    Assert.Equal("Rodent", variety.Genus?.Value);
  }

  [Fact(DisplayName = "SetTraits: it should store a genus at the maximum length.")]
  public void Given_MaximumGenus_When_SetTraits_Then_Changed()
  {
    Variety variety = new VarietyBuilder().WithKey("pikachu").Build();
    variety.ClearChanges();
    string value = new('a', Genus.MaximumLength);

    variety.SetTraits(false, null, new Genus(value));

    Assert.Equal(value, variety.Genus?.Value);
    VarietyTraitsChanged changed = Assert.IsType<VarietyTraitsChanged>(Assert.Single(variety.Changes));
    Assert.Equal(value, changed.Genus?.Value);
  }

  [Fact(DisplayName = "Delete: it should delete the variety and ignore a second deletion.")]
  public void Given_Variety_When_Delete_Then_DeletedOnce()
  {
    Variety variety = new VarietyBuilder().WithKey("pikachu").Build();
    variety.ClearChanges();
    DateTime deletedOn = new(2026, 6, 7, 8, 9, 10, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    variety.Delete(deletedOn, userId);

    Assert.True(variety.IsDeleted);
    Assert.Equal(deletedOn, variety.UpdatedOn);
    Assert.Equal(userId, variety.UpdatedBy);
    Assert.IsType<VarietyDeleted>(Assert.Single(variety.Changes));

    variety.ClearChanges();
    variety.Delete();
    Assert.Empty(variety.Changes);
    Assert.True(variety.IsDeleted);
  }

  [Fact(DisplayName = "LoadFromChanges: it should restore a variety from its event history.")]
  public void Given_History_When_LoadFromChanges_Then_StateRestored()
  {
    PokemonSpecies species = new SpeciesBuilder().WithKey("pikachu").WithNumber(25).Build();
    Variety original = new VarietyBuilder().WithSpecies(species).WithKey("pikachu").Build();
    original.Rename(new Name("Pikachu"));
    original.Describe(new Description("Variety."));
    original.SetDefault();
    original.SetTraits(true, new GenderRatio(4), new Genus("Mouse"));
    original.SetKey(new Key("raichu"));
    original.SetDefault(false);
    original.SetTraits(false, new GenderRatio(GenderRatio.AllMale), new Genus("Lightning"));
    original.Delete();

    Variety restored = new();
    restored.LoadFromChanges(original.Id.StreamId, original.Changes);

    Assert.Equal(original.Id, restored.Id);
    Assert.Equal(original.WorldId, restored.WorldId);
    Assert.Equal(species.Id, restored.SpeciesId);
    Assert.Equal("raichu", restored.Key.Value);
    Assert.Equal("Pikachu", restored.Name?.Value);
    Assert.Equal("Variety.", restored.Description?.Value);
    Assert.False(restored.IsDefault);
    Assert.False(restored.CanChangeForm);
    Assert.Equal(GenderRatio.AllMale, restored.GenderRatio?.Value);
    Assert.Equal("Lightning", restored.Genus?.Value);
    Assert.True(restored.IsDeleted);
    Assert.Equal(original.Version, restored.Version);
    Assert.False(restored.HasChanges);
  }

  [Fact(DisplayName = "Equals/GetHashCode/ToString: it should compare by identifier and prefer the name.")]
  public void Given_SameId_When_Equals_Then_True()
  {
    WorldId worldId = WorldId.NewId();
    Guid id = _faker.Random.Guid();
    Variety left = new VarietyBuilder().WithWorldId(worldId).WithId(id).WithKey("left").Build();
    Variety right = new VarietyBuilder().WithWorldId(worldId).WithId(id).WithKey("right").Build();
    left.Rename(new Name("Left Variety"));

    Assert.True(left.Equals(right));
    Assert.Equal(left.GetHashCode(), right.GetHashCode());
    Assert.StartsWith("Left Variety | ", left.ToString());
    Assert.Contains(left.Id.ToString(), left.ToString());
    Assert.StartsWith("right | ", right.ToString());
    Assert.False(left.Equals(new VarietyBuilder().WithWorldId(worldId).Build()));
    Assert.False(left.Equals(new VarietyBuilder().WithId(id).Build()));
    Assert.False(left.Equals(null));
  }
}
