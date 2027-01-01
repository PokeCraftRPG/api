using Bogus;
using PokeGame.Builders;
using PokeGame.Core.Forms.Events;
using PokeGame.Core.Species;
using PokeGame.Core.Varieties;
using PokeGame.Core.Worlds;

namespace PokeGame.Core.Forms;

[Trait(Traits.Category, Categories.Unit)]
public class FormTests
{
  private readonly Faker _faker = new();

  [Fact(DisplayName = "It should construct a form from its id, variety and key.")]
  public void Given_Variety_When_ctor_Then_Form()
  {
    World world = new WorldBuilder().WithKey("kanto").Build();
    PokemonSpecies species = new SpeciesBuilder().WithWorld(world).WithKey("pikachu").WithNumber(25).Build();
    Variety variety = new VarietyBuilder().WithSpecies(species).WithKey("pikachu").Build();
    FormId id = FormId.NewId(world.Id);
    DateTime createdOn = new(2026, 2, 3, 4, 5, 6, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    Form form = new(id, variety, new Key("  pikachu  "), createdOn, userId);

    Assert.Equal(id, form.Id);
    Assert.Equal(world.Id, form.WorldId);
    Assert.Equal(id.EntityId, form.EntityId);
    Assert.Equal(species.Id, form.SpeciesId);
    Assert.Equal(variety.Id, form.VarietyId);
    Assert.False(form.IsDefault);
    Assert.Equal("pikachu", form.Key.Value);
    Assert.Null(form.Name);
    Assert.Null(form.Description);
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
    Assert.Equal("pikachu", created.Key.Value);
  }

  [Fact(DisplayName = "It should construct a form from a variety in the same world.")]
  public void Given_Variety_When_ctor_Then_SpeciesAndVarietyStored()
  {
    World world = new WorldBuilder().WithKey("kanto").Build();
    PokemonSpecies species = new SpeciesBuilder().WithWorld(world).WithKey("pikachu").Build();
    Variety variety = new VarietyBuilder().WithSpecies(species).WithKey("pikachu").Build();
    FormId id = FormId.NewId(world.Id);

    Form form = new(id, variety, new Key("pikachu-rock-star"));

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
    Assert.Null(form.CreatedBy);
  }

  [Fact(DisplayName = "It should throw WorldMismatchException when the variety belongs to another world.")]
  public void Given_VarietyInAnotherWorld_When_ctor_Then_WorldMismatchException()
  {
    FormId id = FormId.NewId(WorldId.NewId());
    Variety variety = new VarietyBuilder().WithKey("pikachu").Build();

    WorldMismatchException exception = Assert.Throws<WorldMismatchException>(
      () => new Form(id, variety, new Key("pikachu")));

    Assert.Equal("The entities do not belong to the same world.", exception.Message);
    Assert.Equal(id.WorldId, exception.Data["SourceWorldId"]);
    Assert.Equal(Form.EntityType, exception.Data["SourceEntityType"]);
    Assert.Equal(id.EntityId, exception.Data["SourceEntityId"]);
    Assert.Equal(variety.WorldId, exception.Data["TargetWorldId"]);
    Assert.Equal(Variety.EntityType, exception.Data["TargetEntityType"]);
    Assert.Equal(variety.EntityId, exception.Data["TargetEntityId"]);
    Assert.Equal("variety", exception.Data["ParamName"]);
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

  [Fact(DisplayName = "SetDefault: it should ignore a value that is unchanged, including the initial false flag.")]
  public void Given_SameDefault_When_SetDefault_Then_Ignored()
  {
    Form form = new FormBuilder().WithKey("pikachu").Build();
    form.ClearChanges();

    form.SetDefault(false);
    Assert.False(form.HasChanges);
    Assert.False(form.IsDefault);

    form.SetDefault();
    form.ClearChanges();
    form.SetDefault(true);

    Assert.False(form.HasChanges);
    Assert.True(form.IsDefault);
    Assert.Equal(2, form.Version);
  }

  [Fact(DisplayName = "SetDefault: it should mark the form as default and allow clearing the flag.")]
  public void Given_Form_When_SetDefault_Then_Changed()
  {
    Form form = new FormBuilder().WithKey("pikachu").Build();
    form.ClearChanges();
    DateTime changedOn = new(2026, 4, 5, 6, 7, 8, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    form.SetDefault(changedOn: changedOn, userId: userId);

    Assert.True(form.IsDefault);
    Assert.Equal(2, form.Version);
    Assert.Equal(changedOn, form.UpdatedOn);
    Assert.Equal(userId, form.UpdatedBy);
    FormDefaultChanged marked = Assert.IsType<FormDefaultChanged>(Assert.Single(form.Changes));
    Assert.True(marked.IsDefault);

    form.ClearChanges();
    form.SetDefault(false);

    Assert.False(form.IsDefault);
    FormDefaultChanged cleared = Assert.IsType<FormDefaultChanged>(Assert.Single(form.Changes));
    Assert.False(cleared.IsDefault);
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
    Form original = new FormBuilder().WithVariety(variety).WithKey("pikachu").Build();
    original.Rename(new Name("Pikachu"));
    original.Describe(new Description("Form."));
    original.SetDefault();
    original.SetKey(new Key("raichu"));
    original.SetDefault(false);
    original.Delete();

    Form restored = new();
    restored.LoadFromChanges(original.Id.StreamId, original.Changes);

    Assert.Equal(original.Id, restored.Id);
    Assert.Equal(original.WorldId, restored.WorldId);
    Assert.Equal(species.Id, restored.SpeciesId);
    Assert.Equal(variety.Id, restored.VarietyId);
    Assert.Equal("raichu", restored.Key.Value);
    Assert.Equal("Pikachu", restored.Name?.Value);
    Assert.Equal("Form.", restored.Description?.Value);
    Assert.False(restored.IsDefault);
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
