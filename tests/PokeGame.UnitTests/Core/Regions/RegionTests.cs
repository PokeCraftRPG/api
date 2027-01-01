using Bogus;
using PokeGame.Builders;
using PokeGame.Core.Regions.Events;
using PokeGame.Core.Worlds;

namespace PokeGame.Core.Regions;

[Trait(Traits.Category, Categories.Unit)]
public class RegionTests
{
  private readonly Faker _faker = new();

  [Fact(DisplayName = "It should construct a region from its id and key.")]
  public void Given_Arguments_When_ctor_Then_Region()
  {
    World world = new WorldBuilder().WithKey("kanto").Build();
    RegionId id = RegionId.NewId(world.Id);
    DateTime createdOn = new(2026, 2, 3, 4, 5, 6, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    Region region = new(id, new Key("  kanto  "), createdOn, userId);

    Assert.Equal(id, region.Id);
    Assert.Equal(world.Id, region.WorldId);
    Assert.Equal(id.EntityId, region.EntityId);
    Assert.Equal("kanto", region.Key.Value);
    Assert.Null(region.Name);
    Assert.Null(region.Description);
    Assert.Equal(1, region.Version);
    Assert.Equal(createdOn, region.CreatedOn);
    Assert.Equal(userId, region.CreatedBy);
    Assert.False(region.IsDeleted);

    EntityKey entity = region.GetEntityKey();
    Assert.Equal(Region.EntityType, entity.Type);
    Assert.Equal(id.EntityId, entity.Id);
    Assert.Equal(world.Id, entity.WorldId);

    RegionCreated created = Assert.IsType<RegionCreated>(Assert.Single(region.Changes));
    Assert.Equal("kanto", created.Key.Value);
  }

  [Fact(DisplayName = "It should generate an identifier and leave the actor empty when none is supplied.")]
  public void Given_Defaults_When_ctor_Then_GeneratedIdAndEmptyActor()
  {
    Region region = new RegionBuilder().WithKey("defaults").Build();

    Assert.NotEqual(Guid.Empty, region.EntityId);
    Assert.Equal("defaults", region.Key.Value);
    Assert.Equal(region.WorldId, region.GetEntityKey().WorldId);
    Assert.Null(region.CreatedBy);
  }

  [Fact(DisplayName = "It should throw when reading the key before initialization.")]
  public void Given_Uninitialized_When_AccessingKey_Then_InvalidOperationException()
  {
    Region region = new();

    Assert.Throws<InvalidOperationException>(() => region.Key);
  }

  [Fact(DisplayName = "SetKey: it should ignore a value that is unchanged.")]
  public void Given_SameKey_When_SetKey_Then_Ignored()
  {
    Region region = new RegionBuilder().WithKey("kanto").Build();
    region.ClearChanges();

    region.SetKey(new Key("  kanto  "));

    Assert.False(region.HasChanges);
    Assert.Equal("kanto", region.Key.Value);
  }

  [Fact(DisplayName = "SetKey: it should change the key and record an event.")]
  public void Given_NewKey_When_SetKey_Then_Changed()
  {
    Region region = new RegionBuilder().WithKey("kanto").Build();
    region.ClearChanges();
    DateTime changedOn = new(2026, 4, 5, 6, 7, 8, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    region.SetKey(new Key("johto"), changedOn, userId);

    Assert.Equal("johto", region.Key.Value);
    Assert.Equal(changedOn, region.UpdatedOn);
    Assert.Equal(userId, region.UpdatedBy);
    RegionKeyChanged changed = Assert.IsType<RegionKeyChanged>(Assert.Single(region.Changes));
    Assert.Equal("johto", changed.Key.Value);
  }

  [Fact(DisplayName = "Rename: it should ignore a value that is unchanged, including an already empty name.")]
  public void Given_SameName_When_Rename_Then_Ignored()
  {
    Region region = new RegionBuilder().WithKey("kanto").Build();
    region.ClearChanges();

    region.Rename(null);
    Assert.False(region.HasChanges);
    Assert.Null(region.Name);

    region.Rename(new Name("Kanto"));
    region.ClearChanges();
    region.Rename(new Name("  Kanto  "));

    Assert.False(region.HasChanges);
    Assert.Equal("Kanto", region.Name?.Value);
  }

  [Fact(DisplayName = "Rename: it should set, replace and clear the name and record an event.")]
  public void Given_NewName_When_Rename_Then_Changed()
  {
    Region region = new RegionBuilder().WithKey("kanto").Build();
    region.ClearChanges();
    DateTime renamedOn = new(2026, 5, 6, 7, 8, 9, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    region.Rename(new Name("Kanto"), renamedOn, userId);

    Assert.Equal("Kanto", region.Name?.Value);
    Assert.Equal(renamedOn, region.UpdatedOn);
    Assert.Equal(userId, region.UpdatedBy);
    RegionRenamed renamed = Assert.IsType<RegionRenamed>(Assert.Single(region.Changes));
    Assert.Equal("Kanto", renamed.Name?.Value);

    region.ClearChanges();
    region.Rename(new Name("Johto"));

    Assert.Equal("Johto", region.Name?.Value);
    RegionRenamed replaced = Assert.IsType<RegionRenamed>(Assert.Single(region.Changes));
    Assert.Equal("Johto", replaced.Name?.Value);

    region.ClearChanges();
    region.Rename(null);

    Assert.Null(region.Name);
    RegionRenamed cleared = Assert.IsType<RegionRenamed>(Assert.Single(region.Changes));
    Assert.Null(cleared.Name);
  }

  [Fact(DisplayName = "Describe: it should ignore a value that is unchanged, including an already empty description.")]
  public void Given_SameDescription_When_Describe_Then_Ignored()
  {
    Region region = new RegionBuilder().WithKey("kanto").Build();
    region.ClearChanges();

    region.Describe(null);
    Assert.False(region.HasChanges);
    Assert.Null(region.Description);

    region.Describe(new Description("A starting region."));
    region.ClearChanges();
    region.Describe(new Description("  A starting region.  "));

    Assert.False(region.HasChanges);
    Assert.Equal("A starting region.", region.Description?.Value);
  }

  [Fact(DisplayName = "Describe: it should set, replace and clear the description and record an event.")]
  public void Given_NewDescription_When_Describe_Then_Changed()
  {
    Region region = new RegionBuilder().WithKey("kanto").Build();
    region.ClearChanges();
    DateTime describedOn = new(2026, 5, 6, 7, 8, 9, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    region.Describe(new Description("A starting region."), describedOn, userId);

    Assert.Equal("A starting region.", region.Description?.Value);
    Assert.Equal(describedOn, region.UpdatedOn);
    Assert.Equal(userId, region.UpdatedBy);
    RegionDescribed described = Assert.IsType<RegionDescribed>(Assert.Single(region.Changes));
    Assert.Equal("A starting region.", described.Description?.Value);

    region.ClearChanges();
    region.Describe(new Description("Updated region."));

    Assert.Equal("Updated region.", region.Description?.Value);
    RegionDescribed replaced = Assert.IsType<RegionDescribed>(Assert.Single(region.Changes));
    Assert.Equal("Updated region.", replaced.Description?.Value);

    region.ClearChanges();
    region.Describe(null);

    Assert.Null(region.Description);
    RegionDescribed cleared = Assert.IsType<RegionDescribed>(Assert.Single(region.Changes));
    Assert.Null(cleared.Description);
  }

  [Fact(DisplayName = "Delete: it should delete the region and ignore a second deletion.")]
  public void Given_Region_When_Delete_Then_DeletedOnce()
  {
    Region region = new RegionBuilder().WithKey("kanto").Build();
    region.ClearChanges();
    DateTime deletedOn = new(2026, 6, 7, 8, 9, 10, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    region.Delete(deletedOn, userId);

    Assert.True(region.IsDeleted);
    Assert.Equal(deletedOn, region.UpdatedOn);
    Assert.Equal(userId, region.UpdatedBy);
    Assert.IsType<RegionDeleted>(Assert.Single(region.Changes));

    region.ClearChanges();
    region.Delete();
    Assert.Empty(region.Changes);
    Assert.True(region.IsDeleted);
  }

  [Fact(DisplayName = "LoadFromChanges: it should restore a region from its event history.")]
  public void Given_History_When_LoadFromChanges_Then_StateRestored()
  {
    Region original = new RegionBuilder().WithKey("kanto").Build();
    original.Rename(new Name("Kanto"));
    original.Describe(new Description("Region."));
    original.SetKey(new Key("johto"));
    original.Delete();

    Region restored = new();
    restored.LoadFromChanges(original.Id.StreamId, original.Changes);

    Assert.Equal(original.Id, restored.Id);
    Assert.Equal(original.WorldId, restored.WorldId);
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
    WorldId worldId = WorldId.NewId();
    Guid id = _faker.Random.Guid();
    Region left = new RegionBuilder().WithWorldId(worldId).WithId(id).WithKey("left").Build();
    Region right = new RegionBuilder().WithWorldId(worldId).WithId(id).WithKey("right").Build();
    left.Rename(new Name("Left Region"));

    Assert.True(left.Equals(right));
    Assert.Equal(left.GetHashCode(), right.GetHashCode());
    Assert.StartsWith("Left Region | ", left.ToString());
    Assert.Contains(left.Id.ToString(), left.ToString());
    Assert.StartsWith("right | ", right.ToString());
    Assert.False(left.Equals(new RegionBuilder().WithWorldId(worldId).Build()));
    Assert.False(left.Equals(new RegionBuilder().WithId(id).Build()));
    Assert.False(left.Equals(null));
  }
}
