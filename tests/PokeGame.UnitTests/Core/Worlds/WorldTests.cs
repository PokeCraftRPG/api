using Bogus;
using PokeGame.Builders;
using PokeGame.Core.Worlds.Events;

namespace PokeGame.Core.Worlds;

[Trait(Traits.Category, Categories.Unit)]
public class WorldTests
{
  private readonly Faker _faker = new();

  [Fact(DisplayName = "It should construct a world from its id, owner and key.")]
  public void Given_Arguments_When_ctor_Then_World()
  {
    WorldId id = WorldId.NewId();
    UserId ownerId = new(Guid.NewGuid());
    DateTime createdOn = new(2026, 2, 3, 4, 5, 6, DateTimeKind.Utc);

    World world = new(id, ownerId, new Key("  kanto-region  "), createdOn);

    Assert.Equal(id, world.Id);
    Assert.Equal(id.ToGuid(), world.EntityId);
    Assert.Equal(ownerId, world.OwnerId);
    Assert.Equal("kanto-region", world.Key.Value);
    Assert.Null(world.Name);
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
    Assert.Equal("kanto-region", created.Key.Value);
  }

  [Fact(DisplayName = "It should generate an identifier when built without an explicit id.")]
  public void Given_Defaults_When_ctor_Then_GeneratedId()
  {
    World world = new WorldBuilder().WithKey("defaults").Build();

    Assert.NotEqual(Guid.Empty, world.Id.ToGuid());
    Assert.Equal("defaults", world.Key.Value);
    Assert.Null(world.GetEntityKey().WorldId);
  }

  [Fact(DisplayName = "It should throw when reading identity fields before initialization.")]
  public void Given_Uninitialized_When_AccessingIdentity_Then_InvalidOperationException()
  {
    World world = new();

    Assert.Throws<InvalidOperationException>(() => world.OwnerId);
    Assert.Throws<InvalidOperationException>(() => world.Key);
  }

  [Fact(DisplayName = "SetKey: it should ignore a value that is unchanged.")]
  public void Given_SameKey_When_SetKey_Then_Ignored()
  {
    World world = new WorldBuilder().WithKey("kanto").Build();
    world.ClearChanges();

    world.SetKey(new Key("  kanto  "));

    Assert.False(world.HasChanges);
    Assert.Equal("kanto", world.Key.Value);
  }

  [Fact(DisplayName = "SetKey: it should change the key and record an event.")]
  public void Given_NewKey_When_SetKey_Then_Changed()
  {
    World world = new WorldBuilder().WithKey("old-name").Build();
    world.ClearChanges();
    DateTime changedOn = new(2026, 4, 5, 6, 7, 8, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    world.SetKey(new Key("new-name"), changedOn, userId);

    Assert.Equal("new-name", world.Key.Value);
    Assert.Equal(changedOn, world.UpdatedOn);
    Assert.Equal(userId, world.UpdatedBy);
    WorldKeyChanged changed = Assert.IsType<WorldKeyChanged>(Assert.Single(world.Changes));
    Assert.Equal("new-name", changed.Key.Value);
  }

  [Fact(DisplayName = "Rename: it should ignore a value that is unchanged, including an already empty name.")]
  public void Given_SameName_When_Rename_Then_Ignored()
  {
    World world = new WorldBuilder().WithKey("kanto").Build();
    world.ClearChanges();

    world.Rename(null);
    Assert.False(world.HasChanges);
    Assert.Null(world.Name);

    world.Rename(new Name("Kanto"));
    world.ClearChanges();
    world.Rename(new Name("  Kanto  "));

    Assert.False(world.HasChanges);
    Assert.Equal("Kanto", world.Name?.Value);
  }

  [Fact(DisplayName = "Rename: it should set, replace and clear the name and record an event.")]
  public void Given_NewName_When_Rename_Then_Changed()
  {
    World world = new WorldBuilder().WithKey("kanto").Build();
    world.ClearChanges();
    DateTime renamedOn = new(2026, 5, 6, 7, 8, 9, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    world.Rename(new Name("Kanto"), renamedOn, userId);

    Assert.Equal("Kanto", world.Name?.Value);
    Assert.Equal(renamedOn, world.UpdatedOn);
    Assert.Equal(userId, world.UpdatedBy);
    WorldRenamed renamed = Assert.IsType<WorldRenamed>(Assert.Single(world.Changes));
    Assert.Equal("Kanto", renamed.Name?.Value);

    world.ClearChanges();
    world.Rename(new Name("Johto"));

    Assert.Equal("Johto", world.Name?.Value);
    WorldRenamed replaced = Assert.IsType<WorldRenamed>(Assert.Single(world.Changes));
    Assert.Equal("Johto", replaced.Name?.Value);

    world.ClearChanges();
    world.Rename(null);

    Assert.Null(world.Name);
    WorldRenamed cleared = Assert.IsType<WorldRenamed>(Assert.Single(world.Changes));
    Assert.Null(cleared.Name);
  }

  [Fact(DisplayName = "Describe: it should ignore a value that is unchanged, including an already empty description.")]
  public void Given_SameDescription_When_Describe_Then_Ignored()
  {
    World world = new WorldBuilder().WithKey("kanto").Build();
    world.ClearChanges();

    world.Describe(null);
    Assert.False(world.HasChanges);
    Assert.Null(world.Description);

    world.Describe(new Description("A starting region."));
    world.ClearChanges();
    world.Describe(new Description("  A starting region.  "));

    Assert.False(world.HasChanges);
    Assert.Equal("A starting region.", world.Description?.Value);
  }

  [Fact(DisplayName = "Describe: it should set, replace and clear the description and record an event.")]
  public void Given_NewDescription_When_Describe_Then_Changed()
  {
    World world = new WorldBuilder().WithKey("kanto").Build();
    world.ClearChanges();
    DateTime describedOn = new(2026, 5, 6, 7, 8, 9, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    world.Describe(new Description("A starting region."), describedOn, userId);

    Assert.Equal("A starting region.", world.Description?.Value);
    Assert.Equal(describedOn, world.UpdatedOn);
    Assert.Equal(userId, world.UpdatedBy);
    WorldDescribed described = Assert.IsType<WorldDescribed>(Assert.Single(world.Changes));
    Assert.Equal("A starting region.", described.Description?.Value);

    world.ClearChanges();
    world.Describe(new Description("Updated region."));

    Assert.Equal("Updated region.", world.Description?.Value);
    WorldDescribed replaced = Assert.IsType<WorldDescribed>(Assert.Single(world.Changes));
    Assert.Equal("Updated region.", replaced.Description?.Value);

    world.ClearChanges();
    world.Describe(null);

    Assert.Null(world.Description);
    WorldDescribed cleared = Assert.IsType<WorldDescribed>(Assert.Single(world.Changes));
    Assert.Null(cleared.Description);
  }

  [Fact(DisplayName = "Delete: it should delete the world and ignore a second deletion.")]
  public void Given_World_When_Delete_Then_DeletedOnce()
  {
    World world = new WorldBuilder().WithKey("kanto").Build();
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
    World original = new WorldBuilder().WithKey("kanto").Build();
    original.Rename(new Name("Kanto"));
    original.Describe(new Description("Region."));
    original.SetKey(new Key("johto"));
    original.Delete();

    World restored = new();
    restored.LoadFromChanges(original.Id.StreamId, original.Changes);

    Assert.Equal(original.Id, restored.Id);
    Assert.Equal(original.OwnerId, restored.OwnerId);
    Assert.Equal("johto", restored.Key.Value);
    Assert.Equal("Kanto", restored.Name?.Value);
    Assert.Equal("Region.", restored.Description?.Value);
    Assert.True(restored.IsDeleted);
    Assert.Equal(original.Version, restored.Version);
    Assert.False(restored.HasChanges);
  }

  [Fact(DisplayName = "Equals/GetHashCode/ToString: it should compare by identifier and prefer the name.")]
  public void Given_SameId_When_Equals_Then_True()
  {
    Guid id = _faker.Random.Guid();
    World left = new WorldBuilder().WithId(id).WithKey("left").Build();
    World right = new WorldBuilder().WithId(id).WithKey("right").Build();
    left.Rename(new Name("Left World"));

    Assert.True(left.Equals(right));
    Assert.Equal(left.GetHashCode(), right.GetHashCode());
    Assert.Equal("Left World", left.ToString());
    Assert.Equal("right", right.ToString());
    Assert.False(left.Equals(new WorldBuilder().Build()));
    Assert.False(left.Equals(null));
  }
}
