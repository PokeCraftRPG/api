using Bogus;
using PokeGame.Builders;
using PokeGame.Core.Trainers.Events;
using PokeGame.Core.Worlds;

namespace PokeGame.Core.Trainers;

[Trait(Traits.Category, Categories.Unit)]
public class TrainerTests
{
  private readonly Faker _faker = new();

  [Fact(DisplayName = "It should construct a trainer from its id and unique name.")]
  public void Given_Arguments_When_ctor_Then_Trainer()
  {
    World world = new WorldBuilder().WithUniqueName("kanto").Build();
    TrainerId id = TrainerId.NewId(world.Id);
    DateTime createdOn = new(2026, 2, 3, 4, 5, 6, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    Trainer trainer = new(id, new UniqueName("  ash  "), createdOn, userId);

    Assert.Equal(id, trainer.Id);
    Assert.Equal(world.Id, trainer.WorldId);
    Assert.Equal(id.EntityId, trainer.EntityId);
    Assert.Equal("ash", trainer.UniqueName.Value);
    Assert.Null(trainer.DisplayName);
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
    Assert.Equal("ash", created.UniqueName.Value);
  }

  [Fact(DisplayName = "It should generate an identifier and leave the actor empty when none is supplied.")]
  public void Given_Defaults_When_ctor_Then_GeneratedIdAndEmptyActor()
  {
    Trainer trainer = new TrainerBuilder().WithUniqueName("defaults").Build();

    Assert.NotEqual(Guid.Empty, trainer.EntityId);
    Assert.Equal("defaults", trainer.UniqueName.Value);
    Assert.Equal(trainer.WorldId, trainer.GetEntityKey().WorldId);
    Assert.Equal(0, trainer.Money.Value);
    Assert.Null(trainer.CreatedBy);
  }

  [Fact(DisplayName = "It should throw when reading the unique name before initialization.")]
  public void Given_Uninitialized_When_AccessingUniqueName_Then_InvalidOperationException()
  {
    Trainer trainer = new();

    Assert.Throws<InvalidOperationException>(() => trainer.UniqueName);
  }

  [Fact(DisplayName = "It should throw when reading the identifier before initialization.")]
  public void Given_Uninitialized_When_AccessingId_Then_ArgumentException()
  {
    Trainer trainer = new();

    Assert.Throws<ArgumentException>(() => trainer.Id);
  }

  [Fact(DisplayName = "SetUniqueName: it should ignore a value that is unchanged.")]
  public void Given_SameUniqueName_When_SetUniqueName_Then_Ignored()
  {
    Trainer trainer = new TrainerBuilder().WithUniqueName("ash").Build();
    trainer.ClearChanges();

    trainer.SetUniqueName(new UniqueName("  ash  "));

    Assert.False(trainer.HasChanges);
    Assert.Equal("ash", trainer.UniqueName.Value);
    Assert.Equal(1, trainer.Version);
  }

  [Fact(DisplayName = "SetUniqueName: it should change the unique name and record an event.")]
  public void Given_NewUniqueName_When_SetUniqueName_Then_Changed()
  {
    Trainer trainer = new TrainerBuilder().WithUniqueName("ash").Build();
    trainer.ClearChanges();
    DateTime changedOn = new(2026, 4, 5, 6, 7, 8, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    trainer.SetUniqueName(new UniqueName("misty"), changedOn, userId);

    Assert.Equal("misty", trainer.UniqueName.Value);
    Assert.Equal(2, trainer.Version);
    Assert.Equal(changedOn, trainer.UpdatedOn);
    Assert.Equal(userId, trainer.UpdatedBy);
    TrainerUniqueNameChanged changed = Assert.IsType<TrainerUniqueNameChanged>(Assert.Single(trainer.Changes));
    Assert.Equal("misty", changed.UniqueName.Value);
  }

  [Fact(DisplayName = "SetUniqueName: it should throw when the trainer has not been initialized.")]
  public void Given_Uninitialized_When_SetUniqueName_Then_InvalidOperationException()
  {
    Trainer trainer = new();

    Assert.Throws<InvalidOperationException>(() => trainer.SetUniqueName(new UniqueName("ash")));
  }

  [Theory(DisplayName = "SetGender: it should accept every defined gender.")]
  [InlineData(Gender.Male)]
  [InlineData(Gender.Female)]
  public void Given_DefinedGender_When_SetGender_Then_GenderStored(Gender gender)
  {
    Trainer trainer = new TrainerBuilder().WithUniqueName("ash").Build();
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
    Trainer trainer = new TrainerBuilder().WithUniqueName("ash").Build();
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
    Trainer trainer = new TrainerBuilder().WithUniqueName("ash").WithGender(Gender.Male).Build();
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
    Trainer trainer = new TrainerBuilder().WithUniqueName("ash").Build();
    trainer.ClearChanges();

    ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(() => trainer.SetGender(gender));

    Assert.Equal("gender", exception.ParamName);
    Assert.Null(trainer.Gender);
    Assert.False(trainer.HasChanges);
  }

  [Fact(DisplayName = "SetLicense: it should store a formatted license and record an event.")]
  public void Given_License_When_SetLicense_Then_Changed()
  {
    Trainer trainer = new TrainerBuilder().WithUniqueName("ash").Build();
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
    Trainer trainer = new TrainerBuilder().WithUniqueName("ash").Build();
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
    Trainer trainer = new TrainerBuilder().WithUniqueName("ash").WithLicense("ash-001").Build();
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
    Trainer trainer = new TrainerBuilder().WithUniqueName("ash").Build();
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
    Trainer trainer = new TrainerBuilder().WithUniqueName("ash").WithMoney(1).Build();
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
    Trainer trainer = new TrainerBuilder().WithUniqueName("ash").Build();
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
    Trainer trainer = new TrainerBuilder().WithUniqueName("ash").Build();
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
    Trainer trainer = new TrainerBuilder().WithUniqueName("ash").WithSprite("https://example.com/ash.png").Build();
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
    Trainer trainer = new TrainerBuilder().WithUniqueName("ash").Build();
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
    Trainer trainer = new TrainerBuilder().WithUniqueName("ash").Build();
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
    Trainer trainer = new TrainerBuilder().WithUniqueName("ash").WithPlayerId(first).Build();
    trainer.ClearChanges();

    trainer.SetPlayer(second);
    Assert.Equal(second, trainer.PlayerId);

    trainer.ClearChanges();
    trainer.SetPlayer(null);

    Assert.Null(trainer.PlayerId);
    TrainerPlayerChanged cleared = Assert.IsType<TrainerPlayerChanged>(Assert.Single(trainer.Changes));
    Assert.Null(cleared.PlayerId);
  }

  [Fact(DisplayName = "Update: it should ignore absent optionals and identical values.")]
  public void Given_NoMeaningfulChanges_When_Update_Then_Ignored()
  {
    Trainer trainer = new TrainerBuilder().WithUniqueName("ash").Build();
    trainer.Update(new Optional<DisplayName>(new DisplayName("Ash")), description: null);
    trainer.ClearChanges();

    trainer.Update(displayName: null, description: null);
    trainer.Update(new Optional<DisplayName>(new DisplayName("Ash")), description: null);

    Assert.False(trainer.HasChanges);
    Assert.Equal("Ash", trainer.DisplayName?.Value);
  }

  [Fact(DisplayName = "Update: it should ignore an explicit clear when the field is already empty.")]
  public void Given_EmptyFields_When_Clearing_Then_Ignored()
  {
    Trainer trainer = new TrainerBuilder().WithUniqueName("ash").Build();
    trainer.ClearChanges();

    trainer.Update(new Optional<DisplayName>(null), new Optional<Description>(null));

    Assert.False(trainer.HasChanges);
    Assert.Null(trainer.DisplayName);
    Assert.Null(trainer.Description);
  }

  [Fact(DisplayName = "Update: it should set, replace and clear the display name and description.")]
  public void Given_NewValues_When_Update_Then_Changed()
  {
    Trainer trainer = new TrainerBuilder().WithUniqueName("ash").Build();
    trainer.ClearChanges();
    DateTime updatedOn = new(2026, 5, 6, 7, 8, 9, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    trainer.Update(
      new Optional<DisplayName>(new DisplayName("Ash")),
      new Optional<Description>(new Description("A starting trainer.")),
      updatedOn,
      userId);

    Assert.Equal("Ash", trainer.DisplayName?.Value);
    Assert.Equal("A starting trainer.", trainer.Description?.Value);
    Assert.Equal(updatedOn, trainer.UpdatedOn);
    Assert.Equal(userId, trainer.UpdatedBy);
    TrainerUpdated updated = Assert.IsType<TrainerUpdated>(Assert.Single(trainer.Changes));
    Assert.True(updated.HasChanges);
    Assert.Equal("Ash", updated.DisplayName?.Value?.Value);
    Assert.Equal("A starting trainer.", updated.Description?.Value?.Value);

    trainer.ClearChanges();
    trainer.Update(new Optional<DisplayName>(null), new Optional<Description>(null));

    Assert.Null(trainer.DisplayName);
    Assert.Null(trainer.Description);
    TrainerUpdated cleared = Assert.IsType<TrainerUpdated>(Assert.Single(trainer.Changes));
    Assert.Null(cleared.DisplayName?.Value);
    Assert.Null(cleared.Description?.Value);
  }

  [Fact(DisplayName = "Update: it should record only the fields that actually changed.")]
  public void Given_PartialChange_When_Update_Then_UnchangedFieldOmitted()
  {
    Trainer trainer = new TrainerBuilder().WithUniqueName("ash").Build();
    trainer.Update(new Optional<DisplayName>(new DisplayName("Ash")), new Optional<Description>(new Description("Trainer.")));
    trainer.ClearChanges();

    trainer.Update(new Optional<DisplayName>(new DisplayName("Ash")), new Optional<Description>(new Description("Updated trainer.")));

    TrainerUpdated updated = Assert.IsType<TrainerUpdated>(Assert.Single(trainer.Changes));
    Assert.Null(updated.DisplayName);
    Assert.Equal("Updated trainer.", updated.Description?.Value?.Value);
    Assert.Equal("Ash", trainer.DisplayName?.Value);
    Assert.Equal("Updated trainer.", trainer.Description?.Value);
  }

  [Fact(DisplayName = "Delete: it should delete the trainer and ignore a second deletion.")]
  public void Given_Trainer_When_Delete_Then_DeletedOnce()
  {
    Trainer trainer = new TrainerBuilder().WithUniqueName("ash").Build();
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
    Trainer original = new TrainerBuilder().WithUniqueName("ash").Build();
    original.Update(new Optional<DisplayName>(new DisplayName("Ash")), new Optional<Description>(new Description("Trainer.")));
    original.SetGender(Gender.Male);
    original.SetLicense(new License("ash-001"));
    original.SetMoney(new Money(3000));
    original.SetSprite(new Url("https://example.com/ash.png"));
    original.SetPlayer(playerId);
    original.SetUniqueName(new UniqueName("misty"));
    original.SetGender(Gender.Female);
    original.SetMoney(new Money(4500));
    original.Delete();

    Trainer restored = new();
    restored.LoadFromChanges(original.Id.StreamId, original.Changes);

    Assert.Equal(original.Id, restored.Id);
    Assert.Equal(original.WorldId, restored.WorldId);
    Assert.Equal("misty", restored.UniqueName.Value);
    Assert.Equal("Ash", restored.DisplayName?.Value);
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

  [Fact(DisplayName = "Equals/GetHashCode/ToString: it should compare by identifier and prefer the display name.")]
  public void Given_SameId_When_Equals_Then_True()
  {
    WorldId worldId = WorldId.NewId();
    Guid id = _faker.Random.Guid();
    Trainer left = new TrainerBuilder().WithWorldId(worldId).WithId(id).WithUniqueName("left").Build();
    Trainer right = new TrainerBuilder().WithWorldId(worldId).WithId(id).WithUniqueName("right").Build();
    left.Update(new Optional<DisplayName>(new DisplayName("Left Trainer")));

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
