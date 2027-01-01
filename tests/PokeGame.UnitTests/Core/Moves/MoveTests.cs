using Bogus;
using PokeGame.Builders;
using PokeGame.Core.Moves.Events;
using PokeGame.Core.Worlds;

namespace PokeGame.Core.Moves;

[Trait(Traits.Category, Categories.Unit)]
public class MoveTests
{
  private readonly Faker _faker = new();

  [Fact(DisplayName = "It should construct a move from its id, type, category and key.")]
  public void Given_Arguments_When_ctor_Then_Move()
  {
    World world = new WorldBuilder().WithKey("kanto").Build();
    MoveId id = MoveId.NewId(world.Id);
    DateTime createdOn = new(2026, 2, 3, 4, 5, 6, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    Move move = new(id, PokemonType.Normal, MoveCategory.Physical, new Key("  tackle  "), createdOn, userId);

    Assert.Equal(id, move.Id);
    Assert.Equal(world.Id, move.WorldId);
    Assert.Equal(id.EntityId, move.EntityId);
    Assert.Equal(PokemonType.Normal, move.Type);
    Assert.Equal(MoveCategory.Physical, move.Category);
    Assert.Equal("tackle", move.Key.Value);
    Assert.Null(move.Name);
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
    Assert.Equal("tackle", created.Key.Value);
  }

  [Fact(DisplayName = "It should generate an identifier and leave the actor empty when none is supplied.")]
  public void Given_Defaults_When_ctor_Then_GeneratedIdAndEmptyActor()
  {
    Move move = new MoveBuilder().WithKey("defaults").Build();

    Assert.NotEqual(Guid.Empty, move.EntityId);
    Assert.Equal("defaults", move.Key.Value);
    Assert.Equal(move.WorldId, move.GetEntityKey().WorldId);
    Assert.Null(move.CreatedBy);
  }

  [Theory(DisplayName = "It should accept every defined Pokémon type.")]
  [InlineData(PokemonType.Normal)]
  [InlineData(PokemonType.Fire)]
  [InlineData(PokemonType.Water)]
  public void Given_DefinedType_When_ctor_Then_TypeStored(PokemonType type)
  {
    Move move = new MoveBuilder().WithType(type).WithKey("typed").Build();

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
    Move move = new MoveBuilder().WithCategory(category).WithKey("categorized").Build();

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
      () => new Move(id, type, MoveCategory.Physical, new Key("tackle")));

    Assert.Equal("type", exception.ParamName);
  }

  [Theory(DisplayName = "It should throw ArgumentOutOfRangeException when the move category is not defined.")]
  [InlineData((MoveCategory)(-1))]
  [InlineData((MoveCategory)99)]
  public void Given_UndefinedCategory_When_ctor_Then_ArgumentOutOfRangeException(MoveCategory category)
  {
    MoveId id = MoveId.NewId(WorldId.NewId());

    ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(
      () => new Move(id, PokemonType.Normal, category, new Key("tackle")));

    Assert.Equal("category", exception.ParamName);
  }

  [Fact(DisplayName = "It should throw when reading the key before initialization.")]
  public void Given_Uninitialized_When_AccessingKey_Then_InvalidOperationException()
  {
    Move move = new();

    Assert.Throws<InvalidOperationException>(() => move.Key);
  }

  [Fact(DisplayName = "It should throw when reading the identifier before initialization.")]
  public void Given_Uninitialized_When_AccessingId_Then_ArgumentException()
  {
    Move move = new();

    Assert.Throws<ArgumentException>(() => move.Id);
  }

  [Fact(DisplayName = "SetKey: it should ignore a value that is unchanged.")]
  public void Given_SameKey_When_SetKey_Then_Ignored()
  {
    Move move = new MoveBuilder().WithKey("tackle").Build();
    move.ClearChanges();

    move.SetKey(new Key("  tackle  "));

    Assert.False(move.HasChanges);
    Assert.Equal("tackle", move.Key.Value);
    Assert.Equal(1, move.Version);
  }

  [Fact(DisplayName = "SetKey: it should change the key and record an event.")]
  public void Given_NewKey_When_SetKey_Then_Changed()
  {
    Move move = new MoveBuilder().WithKey("tackle").Build();
    move.ClearChanges();
    DateTime changedOn = new(2026, 4, 5, 6, 7, 8, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    move.SetKey(new Key("ember"), changedOn, userId);

    Assert.Equal("ember", move.Key.Value);
    Assert.Equal(2, move.Version);
    Assert.Equal(changedOn, move.UpdatedOn);
    Assert.Equal(userId, move.UpdatedBy);
    MoveKeyChanged changed = Assert.IsType<MoveKeyChanged>(Assert.Single(move.Changes));
    Assert.Equal("ember", changed.Key.Value);
  }

  [Fact(DisplayName = "SetKey: it should throw when the move has not been initialized.")]
  public void Given_Uninitialized_When_SetKey_Then_InvalidOperationException()
  {
    Move move = new();

    Assert.Throws<InvalidOperationException>(() => move.SetKey(new Key("tackle")));
  }

  [Fact(DisplayName = "SetMechanics: it should ignore values that are unchanged, including already empty mechanics.")]
  public void Given_SameMechanics_When_SetMechanics_Then_Ignored()
  {
    Move move = new MoveBuilder().WithKey("tackle").Build();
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
    Move move = new MoveBuilder().WithKey("tackle").Build();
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
      .WithKey("tackle")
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
    Move move = new MoveBuilder().WithCategory(category).WithKey("ember").Build();
    move.ClearChanges();

    move.SetMechanics(new Accuracy(100), new Power(40), new PowerPoints(25));

    Assert.Equal((byte)40, move.Power?.Value);
    Assert.IsType<MoveMechanicsChanged>(Assert.Single(move.Changes));
  }

  [Fact(DisplayName = "SetMechanics: it should accept accuracy and power points on a status move without power.")]
  public void Given_StatusMove_When_SetMechanicsWithoutPower_Then_Changed()
  {
    Move move = new MoveBuilder().WithCategory(MoveCategory.Status).WithKey("growl").Build();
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
    Move move = new MoveBuilder().WithCategory(MoveCategory.Status).WithKey("growl").Build();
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

  [Fact(DisplayName = "Rename: it should ignore a value that is unchanged, including an already empty name.")]
  public void Given_SameName_When_Rename_Then_Ignored()
  {
    Move move = new MoveBuilder().WithKey("tackle").Build();
    move.ClearChanges();

    move.Rename(null);
    Assert.False(move.HasChanges);
    Assert.Null(move.Name);

    move.Rename(new Name("Tackle"));
    move.ClearChanges();
    move.Rename(new Name("  Tackle  "));

    Assert.False(move.HasChanges);
    Assert.Equal("Tackle", move.Name?.Value);
    Assert.Equal(2, move.Version);
  }

  [Fact(DisplayName = "Rename: it should set, replace and clear the name and record an event.")]
  public void Given_NewName_When_Rename_Then_Changed()
  {
    Move move = new MoveBuilder().WithKey("tackle").Build();
    move.ClearChanges();
    DateTime renamedOn = new(2026, 5, 6, 7, 8, 9, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    move.Rename(new Name("Tackle"), renamedOn, userId);

    Assert.Equal("Tackle", move.Name?.Value);
    Assert.Equal(2, move.Version);
    Assert.Equal(renamedOn, move.UpdatedOn);
    Assert.Equal(userId, move.UpdatedBy);
    MoveRenamed renamed = Assert.IsType<MoveRenamed>(Assert.Single(move.Changes));
    Assert.Equal("Tackle", renamed.Name?.Value);

    move.ClearChanges();
    move.Rename(new Name("Body Slam"));

    Assert.Equal("Body Slam", move.Name?.Value);
    MoveRenamed replaced = Assert.IsType<MoveRenamed>(Assert.Single(move.Changes));
    Assert.Equal("Body Slam", replaced.Name?.Value);

    move.ClearChanges();
    move.Rename(null);

    Assert.Null(move.Name);
    MoveRenamed cleared = Assert.IsType<MoveRenamed>(Assert.Single(move.Changes));
    Assert.Null(cleared.Name);
  }

  [Fact(DisplayName = "Describe: it should ignore a value that is unchanged, including an already empty description.")]
  public void Given_SameDescription_When_Describe_Then_Ignored()
  {
    Move move = new MoveBuilder().WithKey("tackle").Build();
    move.ClearChanges();

    move.Describe(null);
    Assert.False(move.HasChanges);
    Assert.Null(move.Description);

    move.Describe(new Description("A physical attack."));
    move.ClearChanges();
    move.Describe(new Description("  A physical attack.  "));

    Assert.False(move.HasChanges);
    Assert.Equal("A physical attack.", move.Description?.Value);
    Assert.Equal(2, move.Version);
  }

  [Fact(DisplayName = "Describe: it should set, replace and clear the description and record an event.")]
  public void Given_NewDescription_When_Describe_Then_Changed()
  {
    Move move = new MoveBuilder().WithKey("tackle").Build();
    move.ClearChanges();
    DateTime describedOn = new(2026, 5, 6, 7, 8, 9, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    move.Describe(new Description("A physical attack."), describedOn, userId);

    Assert.Equal("A physical attack.", move.Description?.Value);
    Assert.Equal(2, move.Version);
    Assert.Equal(describedOn, move.UpdatedOn);
    Assert.Equal(userId, move.UpdatedBy);
    MoveDescribed described = Assert.IsType<MoveDescribed>(Assert.Single(move.Changes));
    Assert.Equal("A physical attack.", described.Description?.Value);

    move.ClearChanges();
    move.Describe(new Description("Deals damage and has no additional effect."));

    Assert.Equal("Deals damage and has no additional effect.", move.Description?.Value);
    MoveDescribed replaced = Assert.IsType<MoveDescribed>(Assert.Single(move.Changes));
    Assert.Equal("Deals damage and has no additional effect.", replaced.Description?.Value);

    move.ClearChanges();
    move.Describe(null);

    Assert.Null(move.Description);
    MoveDescribed cleared = Assert.IsType<MoveDescribed>(Assert.Single(move.Changes));
    Assert.Null(cleared.Description);
  }

  [Fact(DisplayName = "Delete: it should delete the move and ignore a second deletion.")]
  public void Given_Move_When_Delete_Then_DeletedOnce()
  {
    Move move = new MoveBuilder().WithKey("tackle").Build();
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
      .WithKey("ember")
      .Build();
    original.Rename(new Name("Ember"));
    original.Describe(new Description("A small flame."));
    original.SetMechanics(new Accuracy(100), new Power(40), new PowerPoints(25));
    original.SetKey(new Key("flamethrower"));
    original.SetMechanics(new Accuracy(100), new Power(90), new PowerPoints(15));
    original.Delete();

    Move restored = new();
    restored.LoadFromChanges(original.Id.StreamId, original.Changes);

    Assert.Equal(original.Id, restored.Id);
    Assert.Equal(original.WorldId, restored.WorldId);
    Assert.Equal(PokemonType.Fire, restored.Type);
    Assert.Equal(MoveCategory.Special, restored.Category);
    Assert.Equal("flamethrower", restored.Key.Value);
    Assert.Equal("Ember", restored.Name?.Value);
    Assert.Equal("A small flame.", restored.Description?.Value);
    Assert.Equal((byte)100, restored.Accuracy?.Value);
    Assert.Equal((byte)90, restored.Power?.Value);
    Assert.Equal((byte)15, restored.PowerPoints?.Value);
    Assert.True(restored.IsDeleted);
    Assert.Equal(original.Version, restored.Version);
    Assert.False(restored.HasChanges);
  }

  [Fact(DisplayName = "Equals/GetHashCode/ToString: it should compare by identifier and prefer the name.")]
  public void Given_SameId_When_Equals_Then_True()
  {
    WorldId worldId = WorldId.NewId();
    Guid id = _faker.Random.Guid();
    Move left = new MoveBuilder().WithWorldId(worldId).WithId(id).WithKey("left").Build();
    Move right = new MoveBuilder().WithWorldId(worldId).WithId(id).WithKey("right").Build();
    left.Rename(new Name("Left Move"));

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
