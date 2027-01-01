using Bogus;
using PokeGame.Builders;
using PokeGame.Core.Trainers.Events;
using PokeGame.Core.Worlds;

namespace PokeGame.Core.Trainers;

[Trait(Traits.Category, Categories.Unit)]
public class TrainerTests
{
  private readonly Faker _faker = new();

  [Fact(DisplayName = "It should construct a trainer from its id and key.")]
  public void Given_Arguments_When_ctor_Then_Trainer()
  {
    World world = new WorldBuilder().WithKey("kanto").Build();
    TrainerId id = TrainerId.NewId(world.Id);
    DateTime createdOn = new(2026, 2, 3, 4, 5, 6, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    Trainer trainer = new(id, new Key("  ash  "), createdOn, userId);

    Assert.Equal(id, trainer.Id);
    Assert.Equal(world.Id, trainer.WorldId);
    Assert.Equal(id.EntityId, trainer.EntityId);
    Assert.Equal("ash", trainer.Key.Value);
    Assert.Null(trainer.Name);
    Assert.Null(trainer.Description);
    Assert.Null(trainer.License);
    Assert.Null(trainer.Gender);
    Assert.Equal(0, trainer.Money.Value);
    Assert.Null(trainer.Sprite);
    Assert.Null(trainer.PlayerId);
    Assert.Equal(1, trainer.Version);
    Assert.Equal(createdOn, trainer.CreatedOn);
    Assert.Equal(userId, trainer.CreatedBy);
    Assert.False(trainer.IsDeleted);

    EntityKey entity = trainer.GetEntityKey();
    Assert.Equal(Trainer.EntityType, entity.Type);
    Assert.Equal(id.EntityId, entity.Id);
    Assert.Equal(world.Id, entity.WorldId);

    TrainerCreated created = Assert.IsType<TrainerCreated>(Assert.Single(trainer.Changes));
    Assert.Equal("ash", created.Key.Value);
  }

  [Fact(DisplayName = "It should generate an identifier and leave the actor empty when none is supplied.")]
  public void Given_Defaults_When_ctor_Then_GeneratedIdAndEmptyActor()
  {
    Trainer trainer = new TrainerBuilder().WithKey("defaults").Build();

    Assert.NotEqual(Guid.Empty, trainer.EntityId);
    Assert.Equal("defaults", trainer.Key.Value);
    Assert.Equal(trainer.WorldId, trainer.GetEntityKey().WorldId);
    Assert.Equal(0, trainer.Money.Value);
    Assert.Null(trainer.CreatedBy);
  }

  [Fact(DisplayName = "It should throw when reading the key before initialization.")]
  public void Given_Uninitialized_When_AccessingKey_Then_InvalidOperationException()
  {
    Trainer trainer = new();

    Assert.Throws<InvalidOperationException>(() => trainer.Key);
  }

  [Fact(DisplayName = "It should throw when reading the identifier before initialization.")]
  public void Given_Uninitialized_When_AccessingId_Then_ArgumentException()
  {
    Trainer trainer = new();

    Assert.Throws<ArgumentException>(() => trainer.Id);
  }

  [Fact(DisplayName = "SetKey: it should ignore a value that is unchanged.")]
  public void Given_SameKey_When_SetKey_Then_Ignored()
  {
    Trainer trainer = new TrainerBuilder().WithKey("ash").Build();
    trainer.ClearChanges();

    trainer.SetKey(new Key("  ash  "));

    Assert.False(trainer.HasChanges);
    Assert.Equal("ash", trainer.Key.Value);
    Assert.Equal(1, trainer.Version);
  }

  [Fact(DisplayName = "SetKey: it should change the key and record an event.")]
  public void Given_NewKey_When_SetKey_Then_Changed()
  {
    Trainer trainer = new TrainerBuilder().WithKey("ash").Build();
    trainer.ClearChanges();
    DateTime changedOn = new(2026, 4, 5, 6, 7, 8, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    trainer.SetKey(new Key("misty"), changedOn, userId);

    Assert.Equal("misty", trainer.Key.Value);
    Assert.Equal(2, trainer.Version);
    Assert.Equal(changedOn, trainer.UpdatedOn);
    Assert.Equal(userId, trainer.UpdatedBy);
    TrainerKeyChanged changed = Assert.IsType<TrainerKeyChanged>(Assert.Single(trainer.Changes));
    Assert.Equal("misty", changed.Key.Value);
  }

  [Fact(DisplayName = "SetKey: it should throw when the trainer has not been initialized.")]
  public void Given_Uninitialized_When_SetKey_Then_InvalidOperationException()
  {
    Trainer trainer = new();

    Assert.Throws<InvalidOperationException>(() => trainer.SetKey(new Key("ash")));
  }

  [Theory(DisplayName = "SetGender: it should accept every defined gender.")]
  [InlineData(Gender.Male)]
  [InlineData(Gender.Female)]
  public void Given_DefinedGender_When_SetGender_Then_GenderStored(Gender gender)
  {
    Trainer trainer = new TrainerBuilder().WithKey("ash").Build();
    trainer.ClearChanges();
    DateTime changedOn = new(2026, 4, 5, 6, 7, 8, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    trainer.SetGender(gender, changedOn, userId);

    Assert.Equal(gender, trainer.Gender);
    Assert.Equal(changedOn, trainer.UpdatedOn);
    Assert.Equal(userId, trainer.UpdatedBy);
    TrainerGenderChanged changed = Assert.IsType<TrainerGenderChanged>(Assert.Single(trainer.Changes));
    Assert.Equal(gender, changed.Gender);
  }

  [Fact(DisplayName = "SetGender: it should ignore a value that is unchanged, including an already empty gender.")]
  public void Given_SameGender_When_SetGender_Then_Ignored()
  {
    Trainer trainer = new TrainerBuilder().WithKey("ash").Build();
    trainer.ClearChanges();

    trainer.SetGender(null);
    Assert.False(trainer.HasChanges);
    Assert.Null(trainer.Gender);

    trainer.SetGender(Gender.Female);
    trainer.ClearChanges();
    trainer.SetGender(Gender.Female);

    Assert.False(trainer.HasChanges);
    Assert.Equal(Gender.Female, trainer.Gender);
    Assert.Equal(2, trainer.Version);
  }

  [Fact(DisplayName = "SetGender: it should replace and clear the gender.")]
  public void Given_Gender_When_SetGender_Then_ReplacedAndCleared()
  {
    Trainer trainer = new TrainerBuilder().WithKey("ash").WithGender(Gender.Male).Build();
    trainer.ClearChanges();

    trainer.SetGender(Gender.Female);
    Assert.Equal(Gender.Female, trainer.Gender);
    TrainerGenderChanged replaced = Assert.IsType<TrainerGenderChanged>(Assert.Single(trainer.Changes));
    Assert.Equal(Gender.Female, replaced.Gender);

    trainer.ClearChanges();
    trainer.SetGender(null);

    Assert.Null(trainer.Gender);
    TrainerGenderChanged cleared = Assert.IsType<TrainerGenderChanged>(Assert.Single(trainer.Changes));
    Assert.Null(cleared.Gender);
  }

  [Theory(DisplayName = "SetGender: it should throw ArgumentOutOfRangeException when the gender is not defined.")]
  [InlineData((Gender)(-1))]
  [InlineData((Gender)99)]
  public void Given_UndefinedGender_When_SetGender_Then_ArgumentOutOfRangeException(Gender gender)
  {
    Trainer trainer = new TrainerBuilder().WithKey("ash").Build();
    trainer.ClearChanges();

    ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(() => trainer.SetGender(gender));

    Assert.Equal("gender", exception.ParamName);
    Assert.Null(trainer.Gender);
    Assert.False(trainer.HasChanges);
  }

  [Fact(DisplayName = "SetLicense: it should store a formatted license and record an event.")]
  public void Given_License_When_SetLicense_Then_Changed()
  {
    Trainer trainer = new TrainerBuilder().WithKey("ash").Build();
    trainer.ClearChanges();
    DateTime changedOn = new(2026, 4, 5, 6, 7, 8, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    trainer.SetLicense(new License("  ash-001  "), changedOn, userId);

    Assert.Equal("ASH-001", trainer.License?.Value);
    Assert.Equal(changedOn, trainer.UpdatedOn);
    Assert.Equal(userId, trainer.UpdatedBy);
    TrainerLicenseChanged changed = Assert.IsType<TrainerLicenseChanged>(Assert.Single(trainer.Changes));
    Assert.Equal("ASH-001", changed.License?.Value);
  }

  [Fact(DisplayName = "SetLicense: it should ignore a value that is unchanged, including an already empty license.")]
  public void Given_SameLicense_When_SetLicense_Then_Ignored()
  {
    Trainer trainer = new TrainerBuilder().WithKey("ash").Build();
    trainer.ClearChanges();

    trainer.SetLicense(null);
    Assert.False(trainer.HasChanges);
    Assert.Null(trainer.License);

    trainer.SetLicense(new License("ash-001"));
    trainer.ClearChanges();
    trainer.SetLicense(new License("  ASH-001  "));

    Assert.False(trainer.HasChanges);
    Assert.Equal("ASH-001", trainer.License?.Value);
  }

  [Fact(DisplayName = "SetLicense: it should replace and clear the license.")]
  public void Given_License_When_SetLicense_Then_ReplacedAndCleared()
  {
    Trainer trainer = new TrainerBuilder().WithKey("ash").WithLicense("ash-001").Build();
    trainer.ClearChanges();

    trainer.SetLicense(new License("misty-002"));
    Assert.Equal("MISTY-002", trainer.License?.Value);

    trainer.ClearChanges();
    trainer.SetLicense(null);

    Assert.Null(trainer.License);
    TrainerLicenseChanged cleared = Assert.IsType<TrainerLicenseChanged>(Assert.Single(trainer.Changes));
    Assert.Null(cleared.License);
  }

  [Fact(DisplayName = "SetMoney: it should ignore a value that is unchanged.")]
  public void Given_SameMoney_When_SetMoney_Then_Ignored()
  {
    Trainer trainer = new TrainerBuilder().WithKey("ash").Build();
    trainer.ClearChanges();

    trainer.SetMoney(new Money());
    Assert.False(trainer.HasChanges);
    Assert.Equal(0, trainer.Money.Value);

    trainer.SetMoney(new Money(1500));
    trainer.ClearChanges();
    trainer.SetMoney(new Money(1500));

    Assert.False(trainer.HasChanges);
    Assert.Equal(1500, trainer.Money.Value);
  }

  [Theory(DisplayName = "SetMoney: it should store money at the inclusive bounds and record an event.")]
  [InlineData(Money.MinimumValue)]
  [InlineData(Money.MaximumValue)]
  public void Given_BoundaryMoney_When_SetMoney_Then_Changed(int value)
  {
    Trainer trainer = new TrainerBuilder().WithKey("ash").WithMoney(1).Build();
    trainer.ClearChanges();
    DateTime changedOn = new(2026, 4, 5, 6, 7, 8, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    trainer.SetMoney(new Money(value), changedOn, userId);

    Assert.Equal(value, trainer.Money.Value);
    Assert.Equal(changedOn, trainer.UpdatedOn);
    Assert.Equal(userId, trainer.UpdatedBy);
    TrainerMoneyChanged changed = Assert.IsType<TrainerMoneyChanged>(Assert.Single(trainer.Changes));
    Assert.Equal(value, changed.Money.Value);
  }

  [Fact(DisplayName = "SetSprite: it should store a sprite URL and record an event.")]
  public void Given_Sprite_When_SetSprite_Then_Changed()
  {
    Trainer trainer = new TrainerBuilder().WithKey("ash").Build();
    trainer.ClearChanges();
    DateTime changedOn = new(2026, 4, 5, 6, 7, 8, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());
    Url sprite = new("https://example.com/ash.png");

    trainer.SetSprite(sprite, changedOn, userId);

    Assert.Equal(sprite, trainer.Sprite);
    Assert.Equal(changedOn, trainer.UpdatedOn);
    Assert.Equal(userId, trainer.UpdatedBy);
    TrainerSpriteChanged changed = Assert.IsType<TrainerSpriteChanged>(Assert.Single(trainer.Changes));
    Assert.Equal(sprite, changed.Sprite);
  }

  [Fact(DisplayName = "SetSprite: it should ignore a value that is unchanged, including an already empty sprite.")]
  public void Given_SameSprite_When_SetSprite_Then_Ignored()
  {
    Trainer trainer = new TrainerBuilder().WithKey("ash").Build();
    trainer.ClearChanges();

    trainer.SetSprite(null);
    Assert.False(trainer.HasChanges);
    Assert.Null(trainer.Sprite);

    trainer.SetSprite(new Url("https://example.com/ash.png"));
    trainer.ClearChanges();
    trainer.SetSprite(new Url("  https://example.com/ash.png  "));

    Assert.False(trainer.HasChanges);
    Assert.Equal("https://example.com/ash.png", trainer.Sprite?.Value);
  }

  [Fact(DisplayName = "SetSprite: it should replace and clear the sprite.")]
  public void Given_Sprite_When_SetSprite_Then_ReplacedAndCleared()
  {
    Trainer trainer = new TrainerBuilder().WithKey("ash").WithSprite("https://example.com/ash.png").Build();
    trainer.ClearChanges();

    trainer.SetSprite(new Url("https://example.com/misty.png"));
    Assert.Equal("https://example.com/misty.png", trainer.Sprite?.Value);

    trainer.ClearChanges();
    trainer.SetSprite(null);

    Assert.Null(trainer.Sprite);
    TrainerSpriteChanged cleared = Assert.IsType<TrainerSpriteChanged>(Assert.Single(trainer.Changes));
    Assert.Null(cleared.Sprite);
  }

  [Fact(DisplayName = "SetPlayer: it should assign a player and record an event.")]
  public void Given_Player_When_SetPlayer_Then_Changed()
  {
    Trainer trainer = new TrainerBuilder().WithKey("ash").Build();
    trainer.ClearChanges();
    DateTime changedOn = new(2026, 4, 5, 6, 7, 8, DateTimeKind.Utc);
    UserId actor = new(Guid.NewGuid());
    UserId playerId = new(Guid.NewGuid());

    trainer.SetPlayer(playerId, changedOn, actor);

    Assert.Equal(playerId, trainer.PlayerId);
    Assert.Equal(changedOn, trainer.UpdatedOn);
    Assert.Equal(actor, trainer.UpdatedBy);
    TrainerPlayerChanged changed = Assert.IsType<TrainerPlayerChanged>(Assert.Single(trainer.Changes));
    Assert.Equal(playerId, changed.PlayerId);
  }

  [Fact(DisplayName = "SetPlayer: it should ignore a value that is unchanged, including an already empty player.")]
  public void Given_SamePlayer_When_SetPlayer_Then_Ignored()
  {
    Trainer trainer = new TrainerBuilder().WithKey("ash").Build();
    trainer.ClearChanges();

    trainer.SetPlayer(null);
    Assert.False(trainer.HasChanges);
    Assert.Null(trainer.PlayerId);

    UserId playerId = new(Guid.NewGuid());
    trainer.SetPlayer(playerId);
    trainer.ClearChanges();
    trainer.SetPlayer(new UserId(playerId.EntityId));

    Assert.False(trainer.HasChanges);
    Assert.Equal(playerId, trainer.PlayerId);
  }

  [Fact(DisplayName = "SetPlayer: it should replace and clear the player.")]
  public void Given_Player_When_SetPlayer_Then_ReplacedAndCleared()
  {
    UserId first = new(Guid.NewGuid());
    UserId second = new(Guid.NewGuid());
    Trainer trainer = new TrainerBuilder().WithKey("ash").WithPlayerId(first).Build();
    trainer.ClearChanges();

    trainer.SetPlayer(second);
    Assert.Equal(second, trainer.PlayerId);

    trainer.ClearChanges();
    trainer.SetPlayer(null);

    Assert.Null(trainer.PlayerId);
    TrainerPlayerChanged cleared = Assert.IsType<TrainerPlayerChanged>(Assert.Single(trainer.Changes));
    Assert.Null(cleared.PlayerId);
  }

  [Fact(DisplayName = "Rename: it should ignore a value that is unchanged, including an already empty name.")]
  public void Given_SameName_When_Rename_Then_Ignored()
  {
    Trainer trainer = new TrainerBuilder().WithKey("ash").Build();
    trainer.ClearChanges();

    trainer.Rename(null);
    Assert.False(trainer.HasChanges);
    Assert.Null(trainer.Name);

    trainer.Rename(new Name("Ash"));
    trainer.ClearChanges();
    trainer.Rename(new Name("  Ash  "));

    Assert.False(trainer.HasChanges);
    Assert.Equal("Ash", trainer.Name?.Value);
    Assert.Equal(2, trainer.Version);
  }

  [Fact(DisplayName = "Rename: it should set, replace and clear the name and record an event.")]
  public void Given_NewName_When_Rename_Then_Changed()
  {
    Trainer trainer = new TrainerBuilder().WithKey("ash").Build();
    trainer.ClearChanges();
    DateTime renamedOn = new(2026, 5, 6, 7, 8, 9, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    trainer.Rename(new Name("Ash"), renamedOn, userId);

    Assert.Equal("Ash", trainer.Name?.Value);
    Assert.Equal(2, trainer.Version);
    Assert.Equal(renamedOn, trainer.UpdatedOn);
    Assert.Equal(userId, trainer.UpdatedBy);
    TrainerRenamed renamed = Assert.IsType<TrainerRenamed>(Assert.Single(trainer.Changes));
    Assert.Equal("Ash", renamed.Name?.Value);

    trainer.ClearChanges();
    trainer.Rename(new Name("Misty"));

    Assert.Equal("Misty", trainer.Name?.Value);
    TrainerRenamed replaced = Assert.IsType<TrainerRenamed>(Assert.Single(trainer.Changes));
    Assert.Equal("Misty", replaced.Name?.Value);

    trainer.ClearChanges();
    trainer.Rename(null);

    Assert.Null(trainer.Name);
    TrainerRenamed cleared = Assert.IsType<TrainerRenamed>(Assert.Single(trainer.Changes));
    Assert.Null(cleared.Name);
  }

  [Fact(DisplayName = "Describe: it should ignore a value that is unchanged, including an already empty description.")]
  public void Given_SameDescription_When_Describe_Then_Ignored()
  {
    Trainer trainer = new TrainerBuilder().WithKey("ash").Build();
    trainer.ClearChanges();

    trainer.Describe(null);
    Assert.False(trainer.HasChanges);
    Assert.Null(trainer.Description);

    trainer.Describe(new Description("A starting trainer."));
    trainer.ClearChanges();
    trainer.Describe(new Description("  A starting trainer.  "));

    Assert.False(trainer.HasChanges);
    Assert.Equal("A starting trainer.", trainer.Description?.Value);
    Assert.Equal(2, trainer.Version);
  }

  [Fact(DisplayName = "Describe: it should set, replace and clear the description and record an event.")]
  public void Given_NewDescription_When_Describe_Then_Changed()
  {
    Trainer trainer = new TrainerBuilder().WithKey("ash").Build();
    trainer.ClearChanges();
    DateTime describedOn = new(2026, 5, 6, 7, 8, 9, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    trainer.Describe(new Description("A starting trainer."), describedOn, userId);

    Assert.Equal("A starting trainer.", trainer.Description?.Value);
    Assert.Equal(2, trainer.Version);
    Assert.Equal(describedOn, trainer.UpdatedOn);
    Assert.Equal(userId, trainer.UpdatedBy);
    TrainerDescribed described = Assert.IsType<TrainerDescribed>(Assert.Single(trainer.Changes));
    Assert.Equal("A starting trainer.", described.Description?.Value);

    trainer.ClearChanges();
    trainer.Describe(new Description("Updated trainer."));

    Assert.Equal("Updated trainer.", trainer.Description?.Value);
    TrainerDescribed replaced = Assert.IsType<TrainerDescribed>(Assert.Single(trainer.Changes));
    Assert.Equal("Updated trainer.", replaced.Description?.Value);

    trainer.ClearChanges();
    trainer.Describe(null);

    Assert.Null(trainer.Description);
    TrainerDescribed cleared = Assert.IsType<TrainerDescribed>(Assert.Single(trainer.Changes));
    Assert.Null(cleared.Description);
  }

  [Fact(DisplayName = "Delete: it should delete the trainer and ignore a second deletion.")]
  public void Given_Trainer_When_Delete_Then_DeletedOnce()
  {
    Trainer trainer = new TrainerBuilder().WithKey("ash").Build();
    trainer.ClearChanges();
    DateTime deletedOn = new(2026, 6, 7, 8, 9, 10, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    trainer.Delete(deletedOn, userId);

    Assert.True(trainer.IsDeleted);
    Assert.Equal(deletedOn, trainer.UpdatedOn);
    Assert.Equal(userId, trainer.UpdatedBy);
    Assert.IsType<TrainerDeleted>(Assert.Single(trainer.Changes));

    trainer.ClearChanges();
    trainer.Delete();
    Assert.Empty(trainer.Changes);
    Assert.True(trainer.IsDeleted);
  }

  [Fact(DisplayName = "LoadFromChanges: it should restore a trainer from its event history.")]
  public void Given_History_When_LoadFromChanges_Then_StateRestored()
  {
    UserId playerId = new(Guid.NewGuid());
    Trainer original = new TrainerBuilder().WithKey("ash").Build();
    original.Rename(new Name("Ash"));
    original.Describe(new Description("Trainer."));
    original.SetGender(Gender.Male);
    original.SetLicense(new License("ash-001"));
    original.SetMoney(new Money(3000));
    original.SetSprite(new Url("https://example.com/ash.png"));
    original.SetPlayer(playerId);
    original.SetKey(new Key("misty"));
    original.SetGender(Gender.Female);
    original.SetMoney(new Money(4500));
    original.Delete();

    Trainer restored = new();
    restored.LoadFromChanges(original.Id.StreamId, original.Changes);

    Assert.Equal(original.Id, restored.Id);
    Assert.Equal(original.WorldId, restored.WorldId);
    Assert.Equal("misty", restored.Key.Value);
    Assert.Equal("Ash", restored.Name?.Value);
    Assert.Equal("Trainer.", restored.Description?.Value);
    Assert.Equal(Gender.Female, restored.Gender);
    Assert.Equal("ASH-001", restored.License?.Value);
    Assert.Equal(4500, restored.Money.Value);
    Assert.Equal("https://example.com/ash.png", restored.Sprite?.Value);
    Assert.Equal(playerId, restored.PlayerId);
    Assert.True(restored.IsDeleted);
    Assert.Equal(original.Version, restored.Version);
    Assert.False(restored.HasChanges);
  }

  [Fact(DisplayName = "Equals/GetHashCode/ToString: it should compare by identifier and prefer the name.")]
  public void Given_SameId_When_Equals_Then_True()
  {
    WorldId worldId = WorldId.NewId();
    Guid id = _faker.Random.Guid();
    Trainer left = new TrainerBuilder().WithWorldId(worldId).WithId(id).WithKey("left").Build();
    Trainer right = new TrainerBuilder().WithWorldId(worldId).WithId(id).WithKey("right").Build();
    left.Rename(new Name("Left Trainer"));

    Assert.True(left.Equals(right));
    Assert.Equal(left.GetHashCode(), right.GetHashCode());
    Assert.StartsWith("Left Trainer | ", left.ToString());
    Assert.Contains(left.Id.ToString(), left.ToString());
    Assert.StartsWith("right | ", right.ToString());
    Assert.False(left.Equals(new TrainerBuilder().WithWorldId(worldId).Build()));
    Assert.False(left.Equals(new TrainerBuilder().WithId(id).Build()));
    Assert.False(left.Equals(null));
  }
}
