using Bogus;
using PokeGame.Builders;
using PokeGame.Core.Abilities;
using PokeGame.Core.Forms.Events;
using PokeGame.Core.Species;
using PokeGame.Core.Varieties;
using PokeGame.Core.Worlds;

namespace PokeGame.Core.Forms;

[Trait(Traits.Category, Categories.Unit)]
public class FormTests
{
  private readonly Faker _faker = new();

  [Fact(DisplayName = "It should construct a form from its id, variety, category, key, types, abilities, statistics, yield and size.")]
  public void Given_Variety_When_ctor_Then_Form()
  {
    World world = new WorldBuilder().WithKey("kanto").Build();
    PokemonSpecies species = new SpeciesBuilder().WithWorld(world).WithKey("pikachu").WithNumber(25).Build();
    Variety variety = new VarietyBuilder().WithSpecies(species).WithKey("pikachu").Build();
    Ability ability = new AbilityBuilder().WithWorld(world).WithKey("static").Build();
    FormId id = FormId.NewId(world.Id);
    DateTime createdOn = new(2026, 2, 3, 4, 5, 6, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());
    FormTypes types = new(PokemonType.Electric);
    FormAbilities abilities = new(ability.Id);
    BaseStatistics baseStatistics = new(35, 55, 40, 50, 50, 90);
    FormYield yield = new(112, 0, 0, 0, 0, 0, 2);
    FormSize size = new(4, 60);

    Form form = new(
      id,
      variety,
      FormCategory.Default,
      new Key("  pikachu  "),
      types,
      abilities,
      baseStatistics,
      yield,
      size,
      createdOn,
      userId);

    Assert.Equal(id, form.Id);
    Assert.Equal(world.Id, form.WorldId);
    Assert.Equal(id.EntityId, form.EntityId);
    Assert.Equal(species.Id, form.SpeciesId);
    Assert.Equal(variety.Id, form.VarietyId);
    Assert.Equal(FormCategory.Default, form.Category);
    Assert.Equal("pikachu", form.Key.Value);
    Assert.Null(form.Name);
    Assert.Null(form.Description);
    Assert.Equal(types, form.Types);
    Assert.Equal(abilities, form.Abilities);
    Assert.Equal(baseStatistics, form.BaseStatistics);
    Assert.Equal(yield, form.Yield);
    Assert.Equal(size, form.Size);
    Assert.Null(form.Sprites);
    Assert.Equal(1, form.Version);
    Assert.Equal(createdOn, form.CreatedOn);
    Assert.Equal(userId, form.CreatedBy);
    Assert.False(form.IsDeleted);

    EntityKey entity = form.GetEntityKey();
    Assert.Equal(Form.EntityType, entity.Type);
    Assert.Equal(id.EntityId, entity.Id);
    Assert.Equal(world.Id, entity.WorldId);

    FormCreated created = Assert.IsType<FormCreated>(Assert.Single(form.Changes));
    Assert.Equal(species.Id, created.SpeciesId);
    Assert.Equal(variety.Id, created.VarietyId);
    Assert.Equal(FormCategory.Default, created.Category);
    Assert.Equal("pikachu", created.Key.Value);
    Assert.Equal(types, created.Types);
    Assert.Equal(abilities, created.Abilities);
    Assert.Equal(baseStatistics, created.BaseStatistics);
    Assert.Equal(yield, created.Yield);
    Assert.Equal(size, created.Size);
  }

  [Theory(DisplayName = "It should construct a form for every defined category.")]
  [InlineData(FormCategory.Default)]
  [InlineData(FormCategory.Alternative)]
  [InlineData(FormCategory.BattleOnly)]
  [InlineData(FormCategory.Mega)]
  public void Given_DefinedCategory_When_ctor_Then_Stored(FormCategory category)
  {
    World world = new WorldBuilder().WithKey("kanto").Build();
    Variety variety = new VarietyBuilder().WithWorld(world).WithKey("pikachu").Build();
    Ability ability = new AbilityBuilder().WithWorld(world).Build();
    FormId id = FormId.NewId(world.Id);

    Form form = new(
      id,
      variety,
      category,
      new Key("pikachu"),
      new FormTypes(),
      new FormAbilities(ability.Id),
      new BaseStatistics(1, 1, 1, 1, 1, 1),
      new FormYield(1, 1, 0, 0, 0, 0, 0),
      new FormSize(1, 1));

    Assert.Equal(category, form.Category);
  }

  [Fact(DisplayName = "It should construct a form from a variety in the same world.")]
  public void Given_Variety_When_ctor_Then_SpeciesAndVarietyStored()
  {
    World world = new WorldBuilder().WithKey("kanto").Build();
    PokemonSpecies species = new SpeciesBuilder().WithWorld(world).WithKey("pikachu").Build();
    Variety variety = new VarietyBuilder().WithSpecies(species).WithKey("pikachu").Build();
    Ability ability = new AbilityBuilder().WithWorld(world).Build();
    FormId id = FormId.NewId(world.Id);

    Form form = new(
      id,
      variety,
      FormCategory.Alternative,
      new Key("pikachu-rock-star"),
      new FormTypes(PokemonType.Electric),
      new FormAbilities(ability.Id),
      new BaseStatistics(35, 55, 40, 50, 50, 90),
      new FormYield(112, 0, 0, 0, 0, 0, 2),
      new FormSize(4, 60));

    Assert.Equal(species.Id, form.SpeciesId);
    Assert.Equal(variety.Id, form.VarietyId);
    Assert.Equal("pikachu-rock-star", form.Key.Value);
    FormCreated created = Assert.IsType<FormCreated>(Assert.Single(form.Changes));
    Assert.Equal(species.Id, created.SpeciesId);
    Assert.Equal(variety.Id, created.VarietyId);
  }

  [Fact(DisplayName = "It should generate an identifier and leave the actor empty when none is supplied.")]
  public void Given_Defaults_When_ctor_Then_GeneratedIdAndEmptyActor()
  {
    Form form = new FormBuilder().WithKey("defaults").Build();

    Assert.NotEqual(Guid.Empty, form.EntityId);
    Assert.Equal("defaults", form.Key.Value);
    Assert.Equal(form.WorldId, form.GetEntityKey().WorldId);
    Assert.Equal(form.WorldId, form.SpeciesId.WorldId);
    Assert.Equal(form.WorldId, form.VarietyId.WorldId);
    Assert.Equal(form.WorldId, form.Abilities.PrimaryId.WorldId);
    Assert.Null(form.CreatedBy);
  }

  [Fact(DisplayName = "It should throw WorldMismatchException when the variety belongs to another world.")]
  public void Given_VarietyInAnotherWorld_When_ctor_Then_WorldMismatchException()
  {
    FormId id = FormId.NewId(WorldId.NewId());
    Variety variety = new VarietyBuilder().WithKey("pikachu").Build();
    Ability ability = new AbilityBuilder().WithWorldId(id.WorldId).Build();

    WorldMismatchException exception = Assert.Throws<WorldMismatchException>(
      () => new Form(
        id,
        variety,
        FormCategory.Default,
        new Key("pikachu"),
        new FormTypes(),
        new FormAbilities(ability.Id),
        new BaseStatistics(1, 1, 1, 1, 1, 1),
        new FormYield(1, 1, 0, 0, 0, 0, 0),
        new FormSize(1, 1)));

    Assert.Equal("The entities do not belong to the same world.", exception.Message);
    Assert.Equal(id.WorldId, exception.Data["SourceWorldId"]);
    Assert.Equal(Form.EntityType, exception.Data["SourceEntityType"]);
    Assert.Equal(id.EntityId, exception.Data["SourceEntityId"]);
    Assert.Equal(variety.WorldId, exception.Data["TargetWorldId"]);
    Assert.Equal(Variety.EntityType, exception.Data["TargetEntityType"]);
    Assert.Equal(variety.EntityId, exception.Data["TargetEntityId"]);
    Assert.Equal("variety", exception.Data["ParamName"]);
  }

  [Fact(DisplayName = "It should throw WorldMismatchException when the primary ability belongs to another world.")]
  public void Given_PrimaryAbilityInAnotherWorld_When_ctor_Then_WorldMismatchException()
  {
    World world = new WorldBuilder().WithKey("kanto").Build();
    Variety variety = new VarietyBuilder().WithWorld(world).WithKey("pikachu").Build();
    Ability ability = new AbilityBuilder().WithKey("static").Build();
    FormId id = FormId.NewId(world.Id);

    WorldMismatchException exception = Assert.Throws<WorldMismatchException>(
      () => new Form(
        id,
        variety,
        FormCategory.Default,
        new Key("pikachu"),
        new FormTypes(),
        new FormAbilities(ability.Id),
        new BaseStatistics(1, 1, 1, 1, 1, 1),
        new FormYield(1, 1, 0, 0, 0, 0, 0),
        new FormSize(1, 1)));

    Assert.Equal(id.WorldId, exception.Data["SourceWorldId"]);
    Assert.Equal(ability.WorldId, exception.Data["TargetWorldId"]);
    Assert.Equal(Ability.EntityType, exception.Data["TargetEntityType"]);
    Assert.Equal(ability.EntityId, exception.Data["TargetEntityId"]);
    Assert.Equal("abilities.PrimaryId", exception.Data["ParamName"]);
  }

  [Fact(DisplayName = "It should throw WorldMismatchException when the secondary ability belongs to another world.")]
  public void Given_SecondaryAbilityInAnotherWorld_When_ctor_Then_WorldMismatchException()
  {
    World world = new WorldBuilder().WithKey("kanto").Build();
    Variety variety = new VarietyBuilder().WithWorld(world).WithKey("pikachu").Build();
    Ability primary = new AbilityBuilder().WithWorld(world).WithKey("static").Build();
    Ability secondary = new AbilityBuilder().WithKey("lightning-rod").Build();
    FormId id = FormId.NewId(world.Id);

    WorldMismatchException exception = Assert.Throws<WorldMismatchException>(
      () => new Form(
        id,
        variety,
        FormCategory.Default,
        new Key("pikachu"),
        new FormTypes(),
        new FormAbilities(primary.Id, secondary.Id),
        new BaseStatistics(1, 1, 1, 1, 1, 1),
        new FormYield(1, 1, 0, 0, 0, 0, 0),
        new FormSize(1, 1)));

    Assert.Equal(secondary.WorldId, exception.Data["TargetWorldId"]);
    Assert.Equal("abilities.SecondaryId", exception.Data["ParamName"]);
  }

  [Fact(DisplayName = "It should throw WorldMismatchException when the hidden ability belongs to another world.")]
  public void Given_HiddenAbilityInAnotherWorld_When_ctor_Then_WorldMismatchException()
  {
    World world = new WorldBuilder().WithKey("kanto").Build();
    Variety variety = new VarietyBuilder().WithWorld(world).WithKey("pikachu").Build();
    Ability primary = new AbilityBuilder().WithWorld(world).WithKey("static").Build();
    Ability hidden = new AbilityBuilder().WithKey("lightning-rod").Build();
    FormId id = FormId.NewId(world.Id);

    WorldMismatchException exception = Assert.Throws<WorldMismatchException>(
      () => new Form(
        id,
        variety,
        FormCategory.Default,
        new Key("pikachu"),
        new FormTypes(),
        new FormAbilities(primary.Id, hiddenId: hidden.Id),
        new BaseStatistics(1, 1, 1, 1, 1, 1),
        new FormYield(1, 1, 0, 0, 0, 0, 0),
        new FormSize(1, 1)));

    Assert.Equal(hidden.WorldId, exception.Data["TargetWorldId"]);
    Assert.Equal("abilities.HiddenId", exception.Data["ParamName"]);
  }

  [Theory(DisplayName = "It should throw ArgumentOutOfRangeException when the category is not defined.")]
  [InlineData((FormCategory)(-1))]
  [InlineData((FormCategory)99)]
  public void Given_UndefinedCategory_When_ctor_Then_ArgumentOutOfRangeException(FormCategory category)
  {
    World world = new WorldBuilder().WithKey("kanto").Build();
    Variety variety = new VarietyBuilder().WithWorld(world).WithKey("pikachu").Build();
    Ability ability = new AbilityBuilder().WithWorld(world).Build();
    FormId id = FormId.NewId(world.Id);

    ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(
      () => new Form(
        id,
        variety,
        category,
        new Key("pikachu"),
        new FormTypes(),
        new FormAbilities(ability.Id),
        new BaseStatistics(1, 1, 1, 1, 1, 1),
        new FormYield(1, 1, 0, 0, 0, 0, 0),
        new FormSize(1, 1)));

    Assert.Equal("category", exception.ParamName);
  }

  [Fact(DisplayName = "It should throw when reading the species identifier before initialization.")]
  public void Given_Uninitialized_When_AccessingSpeciesId_Then_InvalidOperationException()
  {
    Form form = new();

    Assert.Throws<InvalidOperationException>(() => form.SpeciesId);
  }

  [Fact(DisplayName = "It should throw when reading the variety identifier before initialization.")]
  public void Given_Uninitialized_When_AccessingVarietyId_Then_InvalidOperationException()
  {
    Form form = new();

    Assert.Throws<InvalidOperationException>(() => form.VarietyId);
  }

  [Fact(DisplayName = "It should throw when reading the key before initialization.")]
  public void Given_Uninitialized_When_AccessingKey_Then_InvalidOperationException()
  {
    Form form = new();

    Assert.Throws<InvalidOperationException>(() => form.Key);
  }

  [Fact(DisplayName = "It should throw when reading the types before initialization.")]
  public void Given_Uninitialized_When_AccessingTypes_Then_InvalidOperationException()
  {
    Form form = new();

    Assert.Throws<InvalidOperationException>(() => form.Types);
  }

  [Fact(DisplayName = "It should throw when reading the abilities before initialization.")]
  public void Given_Uninitialized_When_AccessingAbilities_Then_InvalidOperationException()
  {
    Form form = new();

    Assert.Throws<InvalidOperationException>(() => form.Abilities);
  }

  [Fact(DisplayName = "It should throw when reading the base statistics before initialization.")]
  public void Given_Uninitialized_When_AccessingBaseStatistics_Then_InvalidOperationException()
  {
    Form form = new();

    Assert.Throws<InvalidOperationException>(() => form.BaseStatistics);
  }

  [Fact(DisplayName = "It should throw when reading the yield before initialization.")]
  public void Given_Uninitialized_When_AccessingYield_Then_InvalidOperationException()
  {
    Form form = new();

    Assert.Throws<InvalidOperationException>(() => form.Yield);
  }

  [Fact(DisplayName = "It should throw when reading the size before initialization.")]
  public void Given_Uninitialized_When_AccessingSize_Then_InvalidOperationException()
  {
    Form form = new();

    Assert.Throws<InvalidOperationException>(() => form.Size);
  }

  [Fact(DisplayName = "It should throw when reading the identifier before initialization.")]
  public void Given_Uninitialized_When_AccessingId_Then_ArgumentException()
  {
    Form form = new();

    Assert.Throws<ArgumentException>(() => form.Id);
  }

  [Fact(DisplayName = "SetKey: it should ignore a value that is unchanged.")]
  public void Given_SameKey_When_SetKey_Then_Ignored()
  {
    Form form = new FormBuilder().WithKey("pikachu").Build();
    form.ClearChanges();

    form.SetKey(new Key("  pikachu  "));

    Assert.False(form.HasChanges);
    Assert.Equal("pikachu", form.Key.Value);
    Assert.Equal(1, form.Version);
  }

  [Fact(DisplayName = "SetKey: it should change the key and record an event.")]
  public void Given_NewKey_When_SetKey_Then_Changed()
  {
    Form form = new FormBuilder().WithKey("pikachu").Build();
    form.ClearChanges();
    DateTime changedOn = new(2026, 4, 5, 6, 7, 8, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    form.SetKey(new Key("raichu"), changedOn, userId);

    Assert.Equal("raichu", form.Key.Value);
    Assert.Equal(2, form.Version);
    Assert.Equal(changedOn, form.UpdatedOn);
    Assert.Equal(userId, form.UpdatedBy);
    FormKeyChanged changed = Assert.IsType<FormKeyChanged>(Assert.Single(form.Changes));
    Assert.Equal("raichu", changed.Key.Value);
  }

  [Fact(DisplayName = "SetKey: it should throw when the form has not been initialized.")]
  public void Given_Uninitialized_When_SetKey_Then_InvalidOperationException()
  {
    Form form = new();

    Assert.Throws<InvalidOperationException>(() => form.SetKey(new Key("pikachu")));
  }

  [Fact(DisplayName = "Rename: it should ignore a value that is unchanged, including an already empty name.")]
  public void Given_SameName_When_Rename_Then_Ignored()
  {
    Form form = new FormBuilder().WithKey("pikachu").Build();
    form.ClearChanges();

    form.Rename(null);
    Assert.False(form.HasChanges);
    Assert.Null(form.Name);

    form.Rename(new Name("Pikachu"));
    form.ClearChanges();
    form.Rename(new Name("  Pikachu  "));

    Assert.False(form.HasChanges);
    Assert.Equal("Pikachu", form.Name?.Value);
    Assert.Equal(2, form.Version);
  }

  [Fact(DisplayName = "Rename: it should set, replace and clear the name and record an event.")]
  public void Given_NewName_When_Rename_Then_Changed()
  {
    Form form = new FormBuilder().WithKey("pikachu").Build();
    form.ClearChanges();
    DateTime renamedOn = new(2026, 5, 6, 7, 8, 9, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    form.Rename(new Name("Pikachu"), renamedOn, userId);

    Assert.Equal("Pikachu", form.Name?.Value);
    Assert.Equal(2, form.Version);
    Assert.Equal(renamedOn, form.UpdatedOn);
    Assert.Equal(userId, form.UpdatedBy);
    FormRenamed renamed = Assert.IsType<FormRenamed>(Assert.Single(form.Changes));
    Assert.Equal("Pikachu", renamed.Name?.Value);

    form.ClearChanges();
    form.Rename(new Name("Raichu"));

    Assert.Equal("Raichu", form.Name?.Value);
    FormRenamed replaced = Assert.IsType<FormRenamed>(Assert.Single(form.Changes));
    Assert.Equal("Raichu", replaced.Name?.Value);

    form.ClearChanges();
    form.Rename(null);

    Assert.Null(form.Name);
    FormRenamed cleared = Assert.IsType<FormRenamed>(Assert.Single(form.Changes));
    Assert.Null(cleared.Name);
  }

  [Fact(DisplayName = "Describe: it should ignore a value that is unchanged, including an already empty description.")]
  public void Given_SameDescription_When_Describe_Then_Ignored()
  {
    Form form = new FormBuilder().WithKey("pikachu").Build();
    form.ClearChanges();

    form.Describe(null);
    Assert.False(form.HasChanges);
    Assert.Null(form.Description);

    form.Describe(new Description("A Mouse Pokémon."));
    form.ClearChanges();
    form.Describe(new Description("  A Mouse Pokémon.  "));

    Assert.False(form.HasChanges);
    Assert.Equal("A Mouse Pokémon.", form.Description?.Value);
    Assert.Equal(2, form.Version);
  }

  [Fact(DisplayName = "Describe: it should set, replace and clear the description and record an event.")]
  public void Given_NewDescription_When_Describe_Then_Changed()
  {
    Form form = new FormBuilder().WithKey("pikachu").Build();
    form.ClearChanges();
    DateTime describedOn = new(2026, 5, 6, 7, 8, 9, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    form.Describe(new Description("A Mouse Pokémon."), describedOn, userId);

    Assert.Equal("A Mouse Pokémon.", form.Description?.Value);
    Assert.Equal(2, form.Version);
    Assert.Equal(describedOn, form.UpdatedOn);
    Assert.Equal(userId, form.UpdatedBy);
    FormDescribed described = Assert.IsType<FormDescribed>(Assert.Single(form.Changes));
    Assert.Equal("A Mouse Pokémon.", described.Description?.Value);

    form.ClearChanges();
    form.Describe(new Description("Updated form."));

    Assert.Equal("Updated form.", form.Description?.Value);
    FormDescribed replaced = Assert.IsType<FormDescribed>(Assert.Single(form.Changes));
    Assert.Equal("Updated form.", replaced.Description?.Value);

    form.ClearChanges();
    form.Describe(null);

    Assert.Null(form.Description);
    FormDescribed cleared = Assert.IsType<FormDescribed>(Assert.Single(form.Changes));
    Assert.Null(cleared.Description);
  }

  [Fact(DisplayName = "SetAbilities: it should ignore a value that is unchanged.")]
  public void Given_SameAbilities_When_SetAbilities_Then_Ignored()
  {
    Form form = new FormBuilder().WithKey("pikachu").Build();
    form.ClearChanges();

    form.SetAbilities(new FormAbilities(form.Abilities.PrimaryId, form.Abilities.SecondaryId, form.Abilities.HiddenId));

    Assert.False(form.HasChanges);
    Assert.Equal(1, form.Version);
  }

  [Fact(DisplayName = "SetAbilities: it should store abilities and record an event.")]
  public void Given_NewAbilities_When_SetAbilities_Then_Changed()
  {
    Form form = new FormBuilder().WithKey("pikachu").Build();
    form.ClearChanges();
    DateTime changedOn = new(2026, 4, 5, 6, 7, 8, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());
    Ability primary = new AbilityBuilder().WithWorldId(form.WorldId).WithKey("static").Build();
    Ability secondary = new AbilityBuilder().WithWorldId(form.WorldId).WithKey("lightning-rod").Build();
    FormAbilities abilities = FormAbilities.Create(primary, secondary);

    form.SetAbilities(abilities, changedOn, userId);

    Assert.Equal(abilities, form.Abilities);
    Assert.Equal(2, form.Version);
    Assert.Equal(changedOn, form.UpdatedOn);
    Assert.Equal(userId, form.UpdatedBy);
    FormAbilitiesChanged changed = Assert.IsType<FormAbilitiesChanged>(Assert.Single(form.Changes));
    Assert.Equal(abilities, changed.Abilities);
  }

  [Fact(DisplayName = "SetAbilities: it should throw WorldMismatchException when an ability belongs to another world.")]
  public void Given_AbilityInAnotherWorld_When_SetAbilities_Then_WorldMismatchException()
  {
    Form form = new FormBuilder().WithKey("pikachu").Build();
    form.ClearChanges();
    Ability ability = new AbilityBuilder().WithKey("static").Build();

    WorldMismatchException exception = Assert.Throws<WorldMismatchException>(
      () => form.SetAbilities(new FormAbilities(ability.Id)));

    Assert.Equal(form.WorldId, exception.Data["SourceWorldId"]);
    Assert.Equal(ability.WorldId, exception.Data["TargetWorldId"]);
    Assert.Equal("abilities.PrimaryId", exception.Data["ParamName"]);
    Assert.False(form.HasChanges);
  }

  [Fact(DisplayName = "SetAbilities: it should throw when the form has not been initialized.")]
  public void Given_Uninitialized_When_SetAbilities_Then_ArgumentException()
  {
    Form form = new();
    Ability ability = new AbilityBuilder().Build();

    Assert.Throws<ArgumentException>(() => form.SetAbilities(new FormAbilities(ability.Id)));
  }

  [Fact(DisplayName = "SetBaseStatistics: it should ignore a value that is unchanged.")]
  public void Given_SameBaseStatistics_When_SetBaseStatistics_Then_Ignored()
  {
    BaseStatistics statistics = new(35, 55, 40, 50, 50, 90);
    Form form = new FormBuilder().WithKey("pikachu").WithBaseStatistics(statistics).Build();
    form.ClearChanges();

    form.SetBaseStatistics(new BaseStatistics(35, 55, 40, 50, 50, 90));

    Assert.False(form.HasChanges);
    Assert.Equal(statistics, form.BaseStatistics);
    Assert.Equal(1, form.Version);
  }

  [Fact(DisplayName = "SetBaseStatistics: it should store statistics and record an event.")]
  public void Given_NewBaseStatistics_When_SetBaseStatistics_Then_Changed()
  {
    Form form = new FormBuilder().WithKey("pikachu").Build();
    form.ClearChanges();
    DateTime changedOn = new(2026, 4, 5, 6, 7, 8, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());
    BaseStatistics statistics = new(35, 55, 40, 50, 50, 90);

    form.SetBaseStatistics(statistics, changedOn, userId);

    Assert.Equal(statistics, form.BaseStatistics);
    Assert.Equal(2, form.Version);
    Assert.Equal(changedOn, form.UpdatedOn);
    Assert.Equal(userId, form.UpdatedBy);
    FormBaseStatisticsChanged changed = Assert.IsType<FormBaseStatisticsChanged>(Assert.Single(form.Changes));
    Assert.Equal(statistics, changed.BaseStatistics);
  }

  [Fact(DisplayName = "SetBaseStatistics: it should throw when the form has not been initialized.")]
  public void Given_Uninitialized_When_SetBaseStatistics_Then_InvalidOperationException()
  {
    Form form = new();

    Assert.Throws<InvalidOperationException>(() => form.SetBaseStatistics(new BaseStatistics(1, 1, 1, 1, 1, 1)));
  }

  [Fact(DisplayName = "SetCategory: it should ignore a value that is unchanged.")]
  public void Given_SameCategory_When_SetCategory_Then_Ignored()
  {
    Form form = new FormBuilder().WithKey("pikachu").WithCategory(FormCategory.Default).Build();
    form.ClearChanges();

    form.SetCategory(FormCategory.Default);

    Assert.False(form.HasChanges);
    Assert.Equal(FormCategory.Default, form.Category);
    Assert.Equal(1, form.Version);
  }

  [Theory(DisplayName = "SetCategory: it should switch between Default and Alternative and record an event.")]
  [InlineData(FormCategory.Default, FormCategory.Alternative)]
  [InlineData(FormCategory.Alternative, FormCategory.Default)]
  public void Given_InterchangeableCategory_When_SetCategory_Then_Changed(FormCategory initial, FormCategory next)
  {
    Form form = new FormBuilder().WithKey("pikachu").WithCategory(initial).Build();
    form.ClearChanges();
    DateTime changedOn = new(2026, 4, 5, 6, 7, 8, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    form.SetCategory(next, changedOn, userId);

    Assert.Equal(next, form.Category);
    Assert.Equal(2, form.Version);
    Assert.Equal(changedOn, form.UpdatedOn);
    Assert.Equal(userId, form.UpdatedBy);
    FormCategoryChanged changed = Assert.IsType<FormCategoryChanged>(Assert.Single(form.Changes));
    Assert.Equal(next, changed.Category);
  }

  [Theory(DisplayName = "SetCategory: it should throw ArgumentOutOfRangeException when the category is not defined.")]
  [InlineData((FormCategory)(-1))]
  [InlineData((FormCategory)99)]
  public void Given_UndefinedCategory_When_SetCategory_Then_ArgumentOutOfRangeException(FormCategory category)
  {
    Form form = new FormBuilder().WithKey("pikachu").Build();
    form.ClearChanges();

    ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(() => form.SetCategory(category));

    Assert.Equal("category", exception.ParamName);
    Assert.Equal(FormCategory.Default, form.Category);
    Assert.False(form.HasChanges);
  }

  [Theory(DisplayName = "SetCategory: it should throw InvalidFormCategoryTransitionException when changing to or from a locked category.")]
  [InlineData(FormCategory.Default, FormCategory.Mega)]
  [InlineData(FormCategory.Default, FormCategory.BattleOnly)]
  [InlineData(FormCategory.Mega, FormCategory.Default)]
  [InlineData(FormCategory.BattleOnly, FormCategory.Alternative)]
  public void Given_LockedCategory_When_SetCategory_Then_InvalidFormCategoryTransitionException(FormCategory initial, FormCategory next)
  {
    Form form = new FormBuilder().WithKey("pikachu").WithCategory(initial).Build();
    form.ClearChanges();

    InvalidFormCategoryTransitionException exception = Assert.Throws<InvalidFormCategoryTransitionException>(
      () => form.SetCategory(next));

    Assert.Equal("Only transitions between default and alternative forms are allowed.", exception.Message);
    Assert.Equal(form.WorldId, exception.Data["WorldId"]);
    Assert.Equal(form.EntityId, exception.Data["FormId"]);
    Assert.Equal(initial, exception.Data["CurrentCategory"]);
    Assert.Equal(next, exception.Data["AttemptedCategory"]);
    Assert.Equal(initial, form.Category);
    Assert.False(form.HasChanges);
  }

  [Fact(DisplayName = "SetSize: it should ignore a value that is unchanged.")]
  public void Given_SameSize_When_SetSize_Then_Ignored()
  {
    FormSize size = new(4, 60);
    Form form = new FormBuilder().WithKey("pikachu").WithSize(size).Build();
    form.ClearChanges();

    form.SetSize(new FormSize(4, 60));

    Assert.False(form.HasChanges);
    Assert.Equal(size, form.Size);
    Assert.Equal(1, form.Version);
  }

  [Fact(DisplayName = "SetSize: it should store the size and record an event.")]
  public void Given_NewSize_When_SetSize_Then_Changed()
  {
    Form form = new FormBuilder().WithKey("pikachu").Build();
    form.ClearChanges();
    DateTime changedOn = new(2026, 4, 5, 6, 7, 8, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());
    FormSize size = new(4, 60);

    form.SetSize(size, changedOn, userId);

    Assert.Equal(size, form.Size);
    Assert.Equal(2, form.Version);
    Assert.Equal(changedOn, form.UpdatedOn);
    Assert.Equal(userId, form.UpdatedBy);
    FormSizeChanged changed = Assert.IsType<FormSizeChanged>(Assert.Single(form.Changes));
    Assert.Equal(size, changed.Size);
  }

  [Fact(DisplayName = "SetSize: it should throw when the form has not been initialized.")]
  public void Given_Uninitialized_When_SetSize_Then_InvalidOperationException()
  {
    Form form = new();

    Assert.Throws<InvalidOperationException>(() => form.SetSize(new FormSize(1, 1)));
  }

  [Fact(DisplayName = "SetSprites: it should ignore a value that is unchanged, including an already empty sprite set.")]
  public void Given_SameSprites_When_SetSprites_Then_Ignored()
  {
    Form form = new FormBuilder().WithKey("pikachu").Build();
    form.ClearChanges();

    form.SetSprites(null);
    Assert.False(form.HasChanges);
    Assert.Null(form.Sprites);

    FormSprites sprites = new(new Url("https://example.com/pikachu.png"));
    form.SetSprites(sprites);
    form.ClearChanges();
    form.SetSprites(new FormSprites(new Url("https://example.com/pikachu.png")));

    Assert.False(form.HasChanges);
    Assert.Equal(sprites, form.Sprites);
    Assert.Equal(2, form.Version);
  }

  [Fact(DisplayName = "SetSprites: it should set, replace and clear the sprites and record an event.")]
  public void Given_NewSprites_When_SetSprites_Then_Changed()
  {
    Form form = new FormBuilder().WithKey("pikachu").Build();
    form.ClearChanges();
    DateTime changedOn = new(2026, 4, 5, 6, 7, 8, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());
    FormSprites sprites = new(
      new Url("https://example.com/pikachu.png"),
      new Url("https://example.com/pikachu-shiny.png"));

    form.SetSprites(sprites, changedOn, userId);

    Assert.Equal(sprites, form.Sprites);
    Assert.Equal(2, form.Version);
    Assert.Equal(changedOn, form.UpdatedOn);
    Assert.Equal(userId, form.UpdatedBy);
    FormSpritesChanged changed = Assert.IsType<FormSpritesChanged>(Assert.Single(form.Changes));
    Assert.Equal(sprites, changed.Sprites);

    form.ClearChanges();
    FormSprites replacedSprites = new(new Url("https://example.com/raichu.png"));
    form.SetSprites(replacedSprites);

    Assert.Equal(replacedSprites, form.Sprites);
    FormSpritesChanged replaced = Assert.IsType<FormSpritesChanged>(Assert.Single(form.Changes));
    Assert.Equal(replacedSprites, replaced.Sprites);

    form.ClearChanges();
    form.SetSprites(null);

    Assert.Null(form.Sprites);
    FormSpritesChanged cleared = Assert.IsType<FormSpritesChanged>(Assert.Single(form.Changes));
    Assert.Null(cleared.Sprites);
  }

  [Fact(DisplayName = "SetTypes: it should ignore a value that is unchanged.")]
  public void Given_SameTypes_When_SetTypes_Then_Ignored()
  {
    FormTypes types = new(PokemonType.Electric);
    Form form = new FormBuilder().WithKey("pikachu").WithTypes(types).Build();
    form.ClearChanges();

    form.SetTypes(new FormTypes(PokemonType.Electric));

    Assert.False(form.HasChanges);
    Assert.Equal(types, form.Types);
    Assert.Equal(1, form.Version);
  }

  [Fact(DisplayName = "SetTypes: it should store types and record an event.")]
  public void Given_NewTypes_When_SetTypes_Then_Changed()
  {
    Form form = new FormBuilder().WithKey("pikachu").Build();
    form.ClearChanges();
    DateTime changedOn = new(2026, 4, 5, 6, 7, 8, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());
    FormTypes types = new(PokemonType.Electric);

    form.SetTypes(types, changedOn, userId);

    Assert.Equal(types, form.Types);
    Assert.Equal(2, form.Version);
    Assert.Equal(changedOn, form.UpdatedOn);
    Assert.Equal(userId, form.UpdatedBy);
    FormTypesChanged changed = Assert.IsType<FormTypesChanged>(Assert.Single(form.Changes));
    Assert.Equal(types, changed.Types);
  }

  [Fact(DisplayName = "SetTypes: it should throw when the form has not been initialized.")]
  public void Given_Uninitialized_When_SetTypes_Then_InvalidOperationException()
  {
    Form form = new();

    Assert.Throws<InvalidOperationException>(() => form.SetTypes(new FormTypes()));
  }

  [Fact(DisplayName = "SetYield: it should ignore a value that is unchanged.")]
  public void Given_SameYield_When_SetYield_Then_Ignored()
  {
    FormYield yield = new(112, 0, 0, 0, 0, 0, 2);
    Form form = new FormBuilder().WithKey("pikachu").WithYield(yield).Build();
    form.ClearChanges();

    form.SetYield(new FormYield(112, 0, 0, 0, 0, 0, 2));

    Assert.False(form.HasChanges);
    Assert.Equal(yield, form.Yield);
    Assert.Equal(1, form.Version);
  }

  [Fact(DisplayName = "SetYield: it should store the yield and record an event.")]
  public void Given_NewYield_When_SetYield_Then_Changed()
  {
    Form form = new FormBuilder().WithKey("pikachu").Build();
    form.ClearChanges();
    DateTime changedOn = new(2026, 4, 5, 6, 7, 8, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());
    FormYield yield = new(112, 0, 0, 0, 0, 0, 2);

    form.SetYield(yield, changedOn, userId);

    Assert.Equal(yield, form.Yield);
    Assert.Equal(2, form.Version);
    Assert.Equal(changedOn, form.UpdatedOn);
    Assert.Equal(userId, form.UpdatedBy);
    FormYieldChanged changed = Assert.IsType<FormYieldChanged>(Assert.Single(form.Changes));
    Assert.Equal(yield, changed.Yield);
  }

  [Fact(DisplayName = "SetYield: it should throw when the form has not been initialized.")]
  public void Given_Uninitialized_When_SetYield_Then_InvalidOperationException()
  {
    Form form = new();

    Assert.Throws<InvalidOperationException>(() => form.SetYield(new FormYield(1, 1, 0, 0, 0, 0, 0)));
  }

  [Fact(DisplayName = "Delete: it should delete the form and ignore a second deletion.")]
  public void Given_Form_When_Delete_Then_DeletedOnce()
  {
    Form form = new FormBuilder().WithKey("pikachu").Build();
    form.ClearChanges();
    DateTime deletedOn = new(2026, 6, 7, 8, 9, 10, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    form.Delete(deletedOn, userId);

    Assert.True(form.IsDeleted);
    Assert.Equal(deletedOn, form.UpdatedOn);
    Assert.Equal(userId, form.UpdatedBy);
    Assert.IsType<FormDeleted>(Assert.Single(form.Changes));

    form.ClearChanges();
    form.Delete();
    Assert.Empty(form.Changes);
    Assert.True(form.IsDeleted);
  }

  [Fact(DisplayName = "LoadFromChanges: it should restore a form from its event history.")]
  public void Given_History_When_LoadFromChanges_Then_StateRestored()
  {
    PokemonSpecies species = new SpeciesBuilder().WithKey("pikachu").WithNumber(25).Build();
    Variety variety = new VarietyBuilder().WithSpecies(species).WithKey("pikachu").Build();
    Ability staticAbility = new AbilityBuilder().WithWorldId(variety.WorldId).WithKey("static").Build();
    Ability lightningRod = new AbilityBuilder().WithWorldId(variety.WorldId).WithKey("lightning-rod").Build();
    Form original = new FormBuilder().WithVariety(variety).WithKey("pikachu").Build();
    original.Rename(new Name("Pikachu"));
    original.Describe(new Description("Form."));
    original.SetCategory(FormCategory.Alternative);
    original.SetKey(new Key("raichu"));
    original.SetTypes(new FormTypes(PokemonType.Electric));
    original.SetAbilities(FormAbilities.Create(staticAbility, lightningRod));
    original.SetBaseStatistics(new BaseStatistics(35, 55, 40, 50, 50, 90));
    original.SetYield(new FormYield(112, 0, 0, 0, 0, 0, 2));
    original.SetSize(new FormSize(4, 60));
    original.SetSprites(new FormSprites(new Url("https://example.com/pikachu.png")));
    original.SetSprites(null);
    original.SetCategory(FormCategory.Default);
    original.Delete();

    Form restored = new();
    restored.LoadFromChanges(original.Id.StreamId, original.Changes);

    Assert.Equal(original.Id, restored.Id);
    Assert.Equal(original.WorldId, restored.WorldId);
    Assert.Equal(species.Id, restored.SpeciesId);
    Assert.Equal(variety.Id, restored.VarietyId);
    Assert.Equal(FormCategory.Default, restored.Category);
    Assert.Equal("raichu", restored.Key.Value);
    Assert.Equal("Pikachu", restored.Name?.Value);
    Assert.Equal("Form.", restored.Description?.Value);
    Assert.Equal(PokemonType.Electric, restored.Types.Primary);
    Assert.Equal(staticAbility.Id, restored.Abilities.PrimaryId);
    Assert.Equal(lightningRod.Id, restored.Abilities.SecondaryId);
    Assert.Equal(original.BaseStatistics, restored.BaseStatistics);
    Assert.Equal(original.Yield, restored.Yield);
    Assert.Equal(original.Size, restored.Size);
    Assert.Null(restored.Sprites);
    Assert.True(restored.IsDeleted);
    Assert.Equal(original.Version, restored.Version);
    Assert.False(restored.HasChanges);
  }

  [Fact(DisplayName = "Equals/GetHashCode/ToString: it should compare by identifier and prefer the name.")]
  public void Given_SameId_When_Equals_Then_True()
  {
    WorldId worldId = WorldId.NewId();
    Guid id = _faker.Random.Guid();
    Form left = new FormBuilder().WithWorldId(worldId).WithId(id).WithKey("left").Build();
    Form right = new FormBuilder().WithWorldId(worldId).WithId(id).WithKey("right").Build();
    left.Rename(new Name("Left Form"));

    Assert.True(left.Equals(right));
    Assert.Equal(left.GetHashCode(), right.GetHashCode());
    Assert.StartsWith("Left Form | ", left.ToString());
    Assert.Contains(left.Id.ToString(), left.ToString());
    Assert.StartsWith("right | ", right.ToString());
    Assert.False(left.Equals(new FormBuilder().WithWorldId(worldId).Build()));
    Assert.False(left.Equals(new FormBuilder().WithId(id).Build()));
    Assert.False(left.Equals(null));
  }
}
