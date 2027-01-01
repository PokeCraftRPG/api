using Bogus;
using PokeGame.Builders;
using PokeGame.Core.Moves.Events;
using PokeGame.Core.Worlds;

namespace PokeGame.Core.Moves;

[Trait(Traits.Category, Categories.Unit)]
public class MoveTests
{
  private readonly Faker _faker = new();

  [Fact(DisplayName = "It should construct a move from its id, type, category and unique name.")]
  public void Given_Arguments_When_ctor_Then_Move()
  {
    World world = new WorldBuilder().WithUniqueName("kanto").Build();
    MoveId id = MoveId.NewId(world.Id);
    DateTime createdOn = new(2026, 2, 3, 4, 5, 6, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    Move move = new(id, PokemonType.Normal, MoveCategory.Physical, new UniqueName("  tackle  "), createdOn, userId);

    Assert.Equal(id, move.Id);
    Assert.Equal(world.Id, move.WorldId);
    Assert.Equal(id.EntityId, move.EntityId);
    Assert.Equal(PokemonType.Normal, move.Type);
    Assert.Equal(MoveCategory.Physical, move.Category);
    Assert.Equal("tackle", move.UniqueName.Value);
    Assert.Null(move.DisplayName);
    Assert.Null(move.Description);
    Assert.Null(move.Accuracy);
    Assert.Null(move.Power);
    Assert.Null(move.PowerPoints);
    Assert.Equal(1, move.Version);
    Assert.Equal(createdOn, move.CreatedOn);
    Assert.Equal(userId, move.CreatedBy);
    Assert.False(move.IsDeleted);

    EntityKey entity = move.GetEntityKey();
    Assert.Equal(Move.EntityType, entity.Type);
    Assert.Equal(id.EntityId, entity.Id);
    Assert.Equal(world.Id, entity.WorldId);

    MoveCreated created = Assert.IsType<MoveCreated>(Assert.Single(move.Changes));
    Assert.Equal(PokemonType.Normal, created.Type);
    Assert.Equal(MoveCategory.Physical, created.Category);
    Assert.Equal("tackle", created.UniqueName.Value);
  }

  [Fact(DisplayName = "It should generate an identifier and leave the actor empty when none is supplied.")]
  public void Given_Defaults_When_ctor_Then_GeneratedIdAndEmptyActor()
  {
    Move move = new MoveBuilder().WithUniqueName("defaults").Build();

    Assert.NotEqual(Guid.Empty, move.EntityId);
    Assert.Equal("defaults", move.UniqueName.Value);
    Assert.Equal(move.WorldId, move.GetEntityKey().WorldId);
    Assert.Null(move.CreatedBy);
  }

  [Theory(DisplayName = "It should accept every defined Pokémon type.")]
  [InlineData(PokemonType.Normal)]
  [InlineData(PokemonType.Fire)]
  [InlineData(PokemonType.Water)]
  public void Given_DefinedType_When_ctor_Then_TypeStored(PokemonType type)
  {
    Move move = new MoveBuilder().WithType(type).WithUniqueName("typed").Build();

    Assert.Equal(type, move.Type);
    MoveCreated created = Assert.IsType<MoveCreated>(Assert.Single(move.Changes));
    Assert.Equal(type, created.Type);
  }

  [Theory(DisplayName = "It should accept every defined move category.")]
  [InlineData(MoveCategory.Status)]
  [InlineData(MoveCategory.Physical)]
  [InlineData(MoveCategory.Special)]
  public void Given_DefinedCategory_When_ctor_Then_CategoryStored(MoveCategory category)
  {
    Move move = new MoveBuilder().WithCategory(category).WithUniqueName("categorized").Build();

    Assert.Equal(category, move.Category);
    MoveCreated created = Assert.IsType<MoveCreated>(Assert.Single(move.Changes));
    Assert.Equal(category, created.Category);
  }

  [Theory(DisplayName = "It should throw ArgumentOutOfRangeException when the Pokémon type is not defined.")]
  [InlineData((PokemonType)(-1))]
  [InlineData((PokemonType)99)]
  public void Given_UndefinedType_When_ctor_Then_ArgumentOutOfRangeException(PokemonType type)
  {
    MoveId id = MoveId.NewId(WorldId.NewId());

    ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(
      () => new Move(id, type, MoveCategory.Physical, new UniqueName("tackle")));

    Assert.Equal("type", exception.ParamName);
  }

  [Theory(DisplayName = "It should throw ArgumentOutOfRangeException when the move category is not defined.")]
  [InlineData((MoveCategory)(-1))]
  [InlineData((MoveCategory)99)]
  public void Given_UndefinedCategory_When_ctor_Then_ArgumentOutOfRangeException(MoveCategory category)
  {
    MoveId id = MoveId.NewId(WorldId.NewId());

    ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(
      () => new Move(id, PokemonType.Normal, category, new UniqueName("tackle")));

    Assert.Equal("category", exception.ParamName);
  }

  [Fact(DisplayName = "It should throw when reading the unique name before initialization.")]
  public void Given_Uninitialized_When_AccessingUniqueName_Then_InvalidOperationException()
  {
    Move move = new();

    Assert.Throws<InvalidOperationException>(() => move.UniqueName);
  }

  [Fact(DisplayName = "It should throw when reading the identifier before initialization.")]
  public void Given_Uninitialized_When_AccessingId_Then_ArgumentException()
  {
    Move move = new();

    Assert.Throws<ArgumentException>(() => move.Id);
  }

  [Fact(DisplayName = "SetUniqueName: it should ignore a value that is unchanged.")]
  public void Given_SameUniqueName_When_SetUniqueName_Then_Ignored()
  {
    Move move = new MoveBuilder().WithUniqueName("tackle").Build();
    move.ClearChanges();

    move.SetUniqueName(new UniqueName("  tackle  "));

    Assert.False(move.HasChanges);
    Assert.Equal("tackle", move.UniqueName.Value);
    Assert.Equal(1, move.Version);
  }

  [Fact(DisplayName = "SetUniqueName: it should change the unique name and record an event.")]
  public void Given_NewUniqueName_When_SetUniqueName_Then_Changed()
  {
    Move move = new MoveBuilder().WithUniqueName("tackle").Build();
    move.ClearChanges();
    DateTime changedOn = new(2026, 4, 5, 6, 7, 8, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    move.SetUniqueName(new UniqueName("ember"), changedOn, userId);

    Assert.Equal("ember", move.UniqueName.Value);
    Assert.Equal(2, move.Version);
    Assert.Equal(changedOn, move.UpdatedOn);
    Assert.Equal(userId, move.UpdatedBy);
    MoveUniqueNameChanged changed = Assert.IsType<MoveUniqueNameChanged>(Assert.Single(move.Changes));
    Assert.Equal("ember", changed.UniqueName.Value);
  }

  [Fact(DisplayName = "SetUniqueName: it should throw when the move has not been initialized.")]
  public void Given_Uninitialized_When_SetUniqueName_Then_InvalidOperationException()
  {
    Move move = new();

    Assert.Throws<InvalidOperationException>(() => move.SetUniqueName(new UniqueName("tackle")));
  }

  [Fact(DisplayName = "SetMechanics: it should ignore values that are unchanged, including already empty mechanics.")]
  public void Given_SameMechanics_When_SetMechanics_Then_Ignored()
  {
    Move move = new MoveBuilder().WithUniqueName("tackle").Build();
    move.ClearChanges();

    move.SetMechanics(null, null, null);
    Assert.False(move.HasChanges);
    Assert.Null(move.Accuracy);
    Assert.Null(move.Power);
    Assert.Null(move.PowerPoints);

    move.SetMechanics(new Accuracy(100), new Power(40), new PowerPoints(35));
    move.ClearChanges();
    move.SetMechanics(new Accuracy(100), new Power(40), new PowerPoints(35));

    Assert.False(move.HasChanges);
    Assert.Equal((byte)100, move.Accuracy?.Value);
    Assert.Equal((byte)40, move.Power?.Value);
    Assert.Equal((byte)35, move.PowerPoints?.Value);
    Assert.Equal(2, move.Version);
  }

  [Fact(DisplayName = "SetMechanics: it should set, replace and clear accuracy, power and power points.")]
  public void Given_CombatStats_When_SetMechanics_Then_Changed()
  {
    Move move = new MoveBuilder().WithUniqueName("tackle").Build();
    move.ClearChanges();
    DateTime changedOn = new(2026, 5, 6, 7, 8, 9, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    move.SetMechanics(
      new Accuracy(Accuracy.MinimumValue),
      new Power(Power.MinimumValue),
      new PowerPoints(PowerPoints.MinimumValue),
      changedOn,
      userId);

    Assert.Equal(Accuracy.MinimumValue, move.Accuracy?.Value);
    Assert.Equal(Power.MinimumValue, move.Power?.Value);
    Assert.Equal(PowerPoints.MinimumValue, move.PowerPoints?.Value);
    Assert.Equal(changedOn, move.UpdatedOn);
    Assert.Equal(userId, move.UpdatedBy);
    MoveMechanicsChanged changed = Assert.IsType<MoveMechanicsChanged>(Assert.Single(move.Changes));
    Assert.Equal(Accuracy.MinimumValue, changed.Accuracy?.Value);
    Assert.Equal(Power.MinimumValue, changed.Power?.Value);
    Assert.Equal(PowerPoints.MinimumValue, changed.PowerPoints?.Value);

    move.ClearChanges();
    move.SetMechanics(
      new Accuracy(Accuracy.MaximumValue),
      new Power(Power.MaximumValue),
      new PowerPoints(PowerPoints.MaximumValue));

    Assert.Equal(Accuracy.MaximumValue, move.Accuracy?.Value);
    Assert.Equal(Power.MaximumValue, move.Power?.Value);
    Assert.Equal(PowerPoints.MaximumValue, move.PowerPoints?.Value);

    move.ClearChanges();
    move.SetMechanics(null, null, null);

    Assert.Null(move.Accuracy);
    Assert.Null(move.Power);
    Assert.Null(move.PowerPoints);
    MoveMechanicsChanged cleared = Assert.IsType<MoveMechanicsChanged>(Assert.Single(move.Changes));
    Assert.Null(cleared.Accuracy);
    Assert.Null(cleared.Power);
    Assert.Null(cleared.PowerPoints);
  }

  [Fact(DisplayName = "SetMechanics: it should record a full snapshot when only one field changes.")]
  public void Given_PartialMechanicsChange_When_SetMechanics_Then_SnapshotRecorded()
  {
    Move move = new MoveBuilder()
      .WithUniqueName("tackle")
      .WithAccuracy(100)
      .WithPower(40)
      .WithPowerPoints(35)
      .Build();
    move.ClearChanges();

    move.SetMechanics(new Accuracy(100), new Power(50), new PowerPoints(35));

    MoveMechanicsChanged changed = Assert.IsType<MoveMechanicsChanged>(Assert.Single(move.Changes));
    Assert.Equal((byte)100, changed.Accuracy?.Value);
    Assert.Equal((byte)50, changed.Power?.Value);
    Assert.Equal((byte)35, changed.PowerPoints?.Value);
    Assert.Equal((byte)100, move.Accuracy?.Value);
    Assert.Equal((byte)50, move.Power?.Value);
    Assert.Equal((byte)35, move.PowerPoints?.Value);
  }

  [Theory(DisplayName = "SetMechanics: it should accept power on a damaging move.")]
  [InlineData(MoveCategory.Physical)]
  [InlineData(MoveCategory.Special)]
  public void Given_DamagingCategory_When_SetMechanicsWithPower_Then_PowerStored(MoveCategory category)
  {
    Move move = new MoveBuilder().WithCategory(category).WithUniqueName("ember").Build();
    move.ClearChanges();

    move.SetMechanics(new Accuracy(100), new Power(40), new PowerPoints(25));

    Assert.Equal((byte)40, move.Power?.Value);
    Assert.IsType<MoveMechanicsChanged>(Assert.Single(move.Changes));
  }

  [Fact(DisplayName = "SetMechanics: it should accept accuracy and power points on a status move without power.")]
  public void Given_StatusMove_When_SetMechanicsWithoutPower_Then_Changed()
  {
    Move move = new MoveBuilder().WithCategory(MoveCategory.Status).WithUniqueName("growl").Build();
    move.ClearChanges();

    move.SetMechanics(new Accuracy(100), power: null, new PowerPoints(40));

    Assert.Equal((byte)100, move.Accuracy?.Value);
    Assert.Null(move.Power);
    Assert.Equal((byte)40, move.PowerPoints?.Value);
    MoveMechanicsChanged changed = Assert.IsType<MoveMechanicsChanged>(Assert.Single(move.Changes));
    Assert.Null(changed.Power);
  }

  [Fact(DisplayName = "SetMechanics: it should throw when a status move is given power.")]
  public void Given_StatusMove_When_SetMechanicsWithPower_Then_StatusMoveCannotHavePowerException()
  {
    Move move = new MoveBuilder().WithCategory(MoveCategory.Status).WithUniqueName("growl").Build();
    move.ClearChanges();
    Power power = new(40);

    StatusMoveCannotHavePowerException exception = Assert.Throws<StatusMoveCannotHavePowerException>(
      () => move.SetMechanics(new Accuracy(100), power, new PowerPoints(40)));

    Assert.Equal("A status move cannot have power.", exception.Message);
    Assert.Null(move.Accuracy);
    Assert.Null(move.Power);
    Assert.Null(move.PowerPoints);
    Assert.False(move.HasChanges);
    Assert.Equal(1, move.Version);
  }

  [Fact(DisplayName = "Update: it should ignore absent optionals and identical values.")]
  public void Given_NoMeaningfulChanges_When_Update_Then_Ignored()
  {
    Move move = new MoveBuilder().WithUniqueName("tackle").Build();
    move.Update(new Optional<DisplayName>(new DisplayName("Tackle")), description: null);
    move.ClearChanges();

    move.Update(displayName: null, description: null);
    move.Update(new Optional<DisplayName>(new DisplayName("Tackle")), description: null);

    Assert.False(move.HasChanges);
    Assert.Equal("Tackle", move.DisplayName?.Value);
  }

  [Fact(DisplayName = "Update: it should ignore an explicit clear when the field is already empty.")]
  public void Given_EmptyFields_When_Clearing_Then_Ignored()
  {
    Move move = new MoveBuilder().WithUniqueName("tackle").Build();
    move.ClearChanges();

    move.Update(new Optional<DisplayName>(null), new Optional<Description>(null));

    Assert.False(move.HasChanges);
    Assert.Null(move.DisplayName);
    Assert.Null(move.Description);
  }

  [Fact(DisplayName = "Update: it should set, replace and clear the display name and description.")]
  public void Given_NewValues_When_Update_Then_Changed()
  {
    Move move = new MoveBuilder().WithUniqueName("tackle").Build();
    move.ClearChanges();
    DateTime updatedOn = new(2026, 5, 6, 7, 8, 9, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    move.Update(
      new Optional<DisplayName>(new DisplayName("Tackle")),
      new Optional<Description>(new Description("A physical attack.")),
      updatedOn,
      userId);

    Assert.Equal("Tackle", move.DisplayName?.Value);
    Assert.Equal("A physical attack.", move.Description?.Value);
    Assert.Equal(updatedOn, move.UpdatedOn);
    Assert.Equal(userId, move.UpdatedBy);
    MoveUpdated updated = Assert.IsType<MoveUpdated>(Assert.Single(move.Changes));
    Assert.True(updated.HasChanges);
    Assert.Equal("Tackle", updated.DisplayName?.Value?.Value);
    Assert.Equal("A physical attack.", updated.Description?.Value?.Value);

    move.ClearChanges();
    move.Update(new Optional<DisplayName>(null), new Optional<Description>(null));

    Assert.Null(move.DisplayName);
    Assert.Null(move.Description);
    MoveUpdated cleared = Assert.IsType<MoveUpdated>(Assert.Single(move.Changes));
    Assert.Null(cleared.DisplayName?.Value);
    Assert.Null(cleared.Description?.Value);
  }

  [Fact(DisplayName = "Update: it should record only the fields that actually changed.")]
  public void Given_PartialChange_When_Update_Then_UnchangedFieldOmitted()
  {
    Move move = new MoveBuilder().WithUniqueName("tackle").Build();
    move.Update(new Optional<DisplayName>(new DisplayName("Tackle")), new Optional<Description>(new Description("Normal.")));
    move.ClearChanges();

    move.Update(new Optional<DisplayName>(new DisplayName("Tackle")), new Optional<Description>(new Description("Updated normal.")));

    MoveUpdated updated = Assert.IsType<MoveUpdated>(Assert.Single(move.Changes));
    Assert.Null(updated.DisplayName);
    Assert.Equal("Updated normal.", updated.Description?.Value?.Value);
    Assert.Equal("Tackle", move.DisplayName?.Value);
    Assert.Equal("Updated normal.", move.Description?.Value);
  }

  [Fact(DisplayName = "Delete: it should delete the move and ignore a second deletion.")]
  public void Given_Move_When_Delete_Then_DeletedOnce()
  {
    Move move = new MoveBuilder().WithUniqueName("tackle").Build();
    move.ClearChanges();
    DateTime deletedOn = new(2026, 6, 7, 8, 9, 10, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    move.Delete(deletedOn, userId);

    Assert.True(move.IsDeleted);
    Assert.Equal(deletedOn, move.UpdatedOn);
    Assert.Equal(userId, move.UpdatedBy);
    Assert.IsType<MoveDeleted>(Assert.Single(move.Changes));

    move.ClearChanges();
    move.Delete();
    Assert.Empty(move.Changes);
    Assert.True(move.IsDeleted);
  }

  [Fact(DisplayName = "LoadFromChanges: it should restore a move from its event history.")]
  public void Given_History_When_LoadFromChanges_Then_StateRestored()
  {
    Move original = new MoveBuilder()
      .WithType(PokemonType.Fire)
      .WithCategory(MoveCategory.Special)
      .WithUniqueName("ember")
      .Build();
    original.Update(new Optional<DisplayName>(new DisplayName("Ember")), new Optional<Description>(new Description("A small flame.")));
    original.SetMechanics(new Accuracy(100), new Power(40), new PowerPoints(25));
    original.SetUniqueName(new UniqueName("flamethrower"));
    original.SetMechanics(new Accuracy(100), new Power(90), new PowerPoints(15));
    original.Delete();

    Move restored = new();
    restored.LoadFromChanges(original.Id.StreamId, original.Changes);

    Assert.Equal(original.Id, restored.Id);
    Assert.Equal(original.WorldId, restored.WorldId);
    Assert.Equal(PokemonType.Fire, restored.Type);
    Assert.Equal(MoveCategory.Special, restored.Category);
    Assert.Equal("flamethrower", restored.UniqueName.Value);
    Assert.Equal("Ember", restored.DisplayName?.Value);
    Assert.Equal("A small flame.", restored.Description?.Value);
    Assert.Equal((byte)100, restored.Accuracy?.Value);
    Assert.Equal((byte)90, restored.Power?.Value);
    Assert.Equal((byte)15, restored.PowerPoints?.Value);
    Assert.True(restored.IsDeleted);
    Assert.Equal(original.Version, restored.Version);
    Assert.False(restored.HasChanges);
  }

  [Fact(DisplayName = "Equals/GetHashCode/ToString: it should compare by identifier and prefer the display name.")]
  public void Given_SameId_When_Equals_Then_True()
  {
    WorldId worldId = WorldId.NewId();
    Guid id = _faker.Random.Guid();
    Move left = new MoveBuilder().WithWorldId(worldId).WithId(id).WithUniqueName("left").Build();
    Move right = new MoveBuilder().WithWorldId(worldId).WithId(id).WithUniqueName("right").Build();
    left.Update(new Optional<DisplayName>(new DisplayName("Left Move")));

    Assert.True(left.Equals(right));
    Assert.Equal(left.GetHashCode(), right.GetHashCode());
    Assert.StartsWith("Left Move | ", left.ToString());
    Assert.Contains(left.Id.ToString(), left.ToString());
    Assert.StartsWith("right | ", right.ToString());
    Assert.False(left.Equals(new MoveBuilder().WithWorldId(worldId).Build()));
    Assert.False(left.Equals(new MoveBuilder().WithId(id).Build()));
    Assert.False(left.Equals(null));
  }
}
