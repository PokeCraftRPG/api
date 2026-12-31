using Bogus;
using PokeGame.Builders;
using PokeGame.Core.Worlds.Events;

namespace PokeGame.Core.Worlds;

[Trait(Traits.Category, Categories.Unit)]
public class WorldTests
{
  private readonly Faker _faker = new();

  [Fact(DisplayName = "It should construct a world from its id, owner and unique name.")]
  public void Given_Arguments_When_ctor_Then_World()
  {
    WorldId id = WorldId.NewId();
    UserId ownerId = new(Guid.NewGuid());
    DateTime createdOn = new(2026, 2, 3, 4, 5, 6, DateTimeKind.Utc);

    World world = new(id, ownerId, new UniqueName("  kanto-region  "), createdOn);

    Assert.Equal(id, world.Id);
    Assert.Equal(id.ToGuid(), world.EntityId);
    Assert.Equal(ownerId, world.OwnerId);
    Assert.Equal("kanto-region", world.UniqueName.Value);
    Assert.Null(world.DisplayName);
    Assert.Null(world.Description);
    Assert.Equal(1, world.Version);
    Assert.Equal(createdOn, world.CreatedOn);
    Assert.Equal(ownerId, world.CreatedBy);
    Assert.False(world.IsDeleted);

    EntityKey entity = world.GetEntityKey();
    Assert.Equal(World.EntityType, entity.Type);
    Assert.Equal(id.ToGuid(), entity.Id);
    Assert.Null(entity.WorldId);

    WorldCreated created = Assert.IsType<WorldCreated>(Assert.Single(world.Changes));
    Assert.Equal(ownerId, created.OwnerId);
    Assert.Equal("kanto-region", created.UniqueName.Value);
  }

  [Fact(DisplayName = "It should generate an identifier when built without an explicit id.")]
  public void Given_Defaults_When_ctor_Then_GeneratedId()
  {
    World world = new WorldBuilder().WithUniqueName("defaults").Build();

    Assert.NotEqual(Guid.Empty, world.Id.ToGuid());
    Assert.Equal("defaults", world.UniqueName.Value);
    Assert.Null(world.GetEntityKey().WorldId);
  }

  [Fact(DisplayName = "It should throw when reading identity fields before initialization.")]
  public void Given_Uninitialized_When_AccessingIdentity_Then_InvalidOperationException()
  {
    World world = new();

    Assert.Throws<InvalidOperationException>(() => world.OwnerId);
    Assert.Throws<InvalidOperationException>(() => world.UniqueName);
  }

  [Fact(DisplayName = "SetUniqueName: it should ignore a value that is unchanged.")]
  public void Given_SameUniqueName_When_SetUniqueName_Then_Ignored()
  {
    World world = new WorldBuilder().WithUniqueName("kanto").Build();
    world.ClearChanges();

    world.SetUniqueName(new UniqueName("  kanto  "));

    Assert.False(world.HasChanges);
    Assert.Equal("kanto", world.UniqueName.Value);
  }

  [Fact(DisplayName = "SetUniqueName: it should change the unique name and record an event.")]
  public void Given_NewUniqueName_When_SetUniqueName_Then_Changed()
  {
    World world = new WorldBuilder().WithUniqueName("old-name").Build();
    world.ClearChanges();
    DateTime changedOn = new(2026, 4, 5, 6, 7, 8, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    world.SetUniqueName(new UniqueName("new-name"), changedOn, userId);

    Assert.Equal("new-name", world.UniqueName.Value);
    Assert.Equal(changedOn, world.UpdatedOn);
    Assert.Equal(userId, world.UpdatedBy);
    WorldUniqueNameChanged changed = Assert.IsType<WorldUniqueNameChanged>(Assert.Single(world.Changes));
    Assert.Equal("new-name", changed.UniqueName.Value);
  }

  [Fact(DisplayName = "Update: it should ignore absent optionals and identical values.")]
  public void Given_NoMeaningfulChanges_When_Update_Then_Ignored()
  {
    World world = new WorldBuilder().WithUniqueName("kanto").Build();
    world.Update(new Optional<DisplayName>(new DisplayName("Kanto")), description: null);
    world.ClearChanges();

    world.Update(displayName: null, description: null);
    world.Update(new Optional<DisplayName>(new DisplayName("Kanto")), description: null);

    Assert.False(world.HasChanges);
    Assert.Equal("Kanto", world.DisplayName?.Value);
  }

  [Fact(DisplayName = "Update: it should set, replace and clear the display name and description.")]
  public void Given_NewValues_When_Update_Then_Changed()
  {
    World world = new WorldBuilder().WithUniqueName("kanto").Build();
    world.ClearChanges();
    DateTime updatedOn = new(2026, 5, 6, 7, 8, 9, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    world.Update(
      new Optional<DisplayName>(new DisplayName("Kanto")),
      new Optional<Description>(new Description("A starting region.")),
      updatedOn,
      userId);

    Assert.Equal("Kanto", world.DisplayName?.Value);
    Assert.Equal("A starting region.", world.Description?.Value);
    Assert.Equal(updatedOn, world.UpdatedOn);
    Assert.Equal(userId, world.UpdatedBy);
    WorldUpdated updated = Assert.IsType<WorldUpdated>(Assert.Single(world.Changes));
    Assert.True(updated.HasChanges);
    Assert.Equal("Kanto", updated.DisplayName?.Value?.Value);
    Assert.Equal("A starting region.", updated.Description?.Value?.Value);

    world.ClearChanges();
    world.Update(new Optional<DisplayName>(null), new Optional<Description>(null));

    Assert.Null(world.DisplayName);
    Assert.Null(world.Description);
    WorldUpdated cleared = Assert.IsType<WorldUpdated>(Assert.Single(world.Changes));
    Assert.Null(cleared.DisplayName?.Value);
    Assert.Null(cleared.Description?.Value);
  }

  [Fact(DisplayName = "Update: it should record only the fields that actually changed.")]
  public void Given_PartialChange_When_Update_Then_UnchangedFieldOmitted()
  {
    World world = new WorldBuilder().WithUniqueName("kanto").Build();
    world.Update(new Optional<DisplayName>(new DisplayName("Kanto")), new Optional<Description>(new Description("Region.")));
    world.ClearChanges();

    world.Update(new Optional<DisplayName>(new DisplayName("Kanto")), new Optional<Description>(new Description("Updated region.")));

    WorldUpdated updated = Assert.IsType<WorldUpdated>(Assert.Single(world.Changes));
    Assert.Null(updated.DisplayName);
    Assert.Equal("Updated region.", updated.Description?.Value?.Value);
    Assert.Equal("Kanto", world.DisplayName?.Value);
    Assert.Equal("Updated region.", world.Description?.Value);
  }

  [Fact(DisplayName = "Delete: it should delete the world and ignore a second deletion.")]
  public void Given_World_When_Delete_Then_DeletedOnce()
  {
    World world = new WorldBuilder().WithUniqueName("kanto").Build();
    world.ClearChanges();
    DateTime deletedOn = new(2026, 6, 7, 8, 9, 10, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    world.Delete(deletedOn, userId);

    Assert.True(world.IsDeleted);
    Assert.Equal(deletedOn, world.UpdatedOn);
    Assert.Equal(userId, world.UpdatedBy);
    Assert.IsType<WorldDeleted>(Assert.Single(world.Changes));

    world.ClearChanges();
    world.Delete();
    Assert.Empty(world.Changes);
    Assert.True(world.IsDeleted);
  }

  [Fact(DisplayName = "LoadFromChanges: it should restore a world from its event history.")]
  public void Given_History_When_LoadFromChanges_Then_StateRestored()
  {
    World original = new WorldBuilder().WithUniqueName("kanto").Build();
    original.Update(new Optional<DisplayName>(new DisplayName("Kanto")), new Optional<Description>(new Description("Region.")));
    original.SetUniqueName(new UniqueName("johto"));
    original.Delete();

    World restored = new();
    restored.LoadFromChanges(original.Id.StreamId, original.Changes);

    Assert.Equal(original.Id, restored.Id);
    Assert.Equal(original.OwnerId, restored.OwnerId);
    Assert.Equal("johto", restored.UniqueName.Value);
    Assert.Equal("Kanto", restored.DisplayName?.Value);
    Assert.Equal("Region.", restored.Description?.Value);
    Assert.True(restored.IsDeleted);
    Assert.Equal(original.Version, restored.Version);
    Assert.False(restored.HasChanges);
  }

  [Fact(DisplayName = "Equals/GetHashCode/ToString: it should compare by identifier and prefer the display name.")]
  public void Given_SameId_When_Equals_Then_True()
  {
    Guid id = _faker.Random.Guid();
    World left = new WorldBuilder().WithId(id).WithUniqueName("left").Build();
    World right = new WorldBuilder().WithId(id).WithUniqueName("right").Build();
    left.Update(new Optional<DisplayName>(new DisplayName("Left World")));

    Assert.True(left.Equals(right));
    Assert.Equal(left.GetHashCode(), right.GetHashCode());
    Assert.Equal("Left World", left.ToString());
    Assert.Equal("right", right.ToString());
    Assert.False(left.Equals(new WorldBuilder().Build()));
    Assert.False(left.Equals(null));
  }
}
