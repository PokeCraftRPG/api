using Bogus;
using PokeGame.Builders;
using PokeGame.Core.Regions.Events;
using PokeGame.Core.Worlds;

namespace PokeGame.Core.Regions;

[Trait(Traits.Category, Categories.Unit)]
public class RegionTests
{
  private readonly Faker _faker = new();

  [Fact(DisplayName = "It should construct a region from its id and unique name.")]
  public void Given_Arguments_When_ctor_Then_Region()
  {
    World world = new WorldBuilder().WithUniqueName("kanto").Build();
    RegionId id = RegionId.NewId(world.Id);
    DateTime createdOn = new(2026, 2, 3, 4, 5, 6, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    Region region = new(id, new UniqueName("  kanto  "), createdOn, userId);

    Assert.Equal(id, region.Id);
    Assert.Equal(world.Id, region.WorldId);
    Assert.Equal(id.EntityId, region.EntityId);
    Assert.Equal("kanto", region.UniqueName.Value);
    Assert.Null(region.DisplayName);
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
    Assert.Equal("kanto", created.UniqueName.Value);
  }

  [Fact(DisplayName = "It should generate an identifier and leave the actor empty when none is supplied.")]
  public void Given_Defaults_When_ctor_Then_GeneratedIdAndEmptyActor()
  {
    Region region = new RegionBuilder().WithUniqueName("defaults").Build();

    Assert.NotEqual(Guid.Empty, region.EntityId);
    Assert.Equal("defaults", region.UniqueName.Value);
    Assert.Equal(region.WorldId, region.GetEntityKey().WorldId);
    Assert.Null(region.CreatedBy);
  }

  [Fact(DisplayName = "It should throw when reading the unique name before initialization.")]
  public void Given_Uninitialized_When_AccessingUniqueName_Then_InvalidOperationException()
  {
    Region region = new();

    Assert.Throws<InvalidOperationException>(() => region.UniqueName);
  }

  [Fact(DisplayName = "SetUniqueName: it should ignore a value that is unchanged.")]
  public void Given_SameUniqueName_When_SetUniqueName_Then_Ignored()
  {
    Region region = new RegionBuilder().WithUniqueName("kanto").Build();
    region.ClearChanges();

    region.SetUniqueName(new UniqueName("  kanto  "));

    Assert.False(region.HasChanges);
    Assert.Equal("kanto", region.UniqueName.Value);
  }

  [Fact(DisplayName = "SetUniqueName: it should change the unique name and record an event.")]
  public void Given_NewUniqueName_When_SetUniqueName_Then_Changed()
  {
    Region region = new RegionBuilder().WithUniqueName("kanto").Build();
    region.ClearChanges();
    DateTime changedOn = new(2026, 4, 5, 6, 7, 8, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    region.SetUniqueName(new UniqueName("johto"), changedOn, userId);

    Assert.Equal("johto", region.UniqueName.Value);
    Assert.Equal(changedOn, region.UpdatedOn);
    Assert.Equal(userId, region.UpdatedBy);
    RegionUniqueNameChanged changed = Assert.IsType<RegionUniqueNameChanged>(Assert.Single(region.Changes));
    Assert.Equal("johto", changed.UniqueName.Value);
  }

  [Fact(DisplayName = "Update: it should ignore absent optionals and identical values.")]
  public void Given_NoMeaningfulChanges_When_Update_Then_Ignored()
  {
    Region region = new RegionBuilder().WithUniqueName("kanto").Build();
    region.Update(new Optional<DisplayName>(new DisplayName("Kanto")), description: null);
    region.ClearChanges();

    region.Update(displayName: null, description: null);
    region.Update(new Optional<DisplayName>(new DisplayName("Kanto")), description: null);

    Assert.False(region.HasChanges);
    Assert.Equal("Kanto", region.DisplayName?.Value);
  }

  [Fact(DisplayName = "Update: it should ignore an explicit clear when the field is already empty.")]
  public void Given_EmptyFields_When_Clearing_Then_Ignored()
  {
    Region region = new RegionBuilder().WithUniqueName("kanto").Build();
    region.ClearChanges();

    region.Update(new Optional<DisplayName>(null), new Optional<Description>(null));

    Assert.False(region.HasChanges);
    Assert.Null(region.DisplayName);
    Assert.Null(region.Description);
  }

  [Fact(DisplayName = "Update: it should set, replace and clear the display name and description.")]
  public void Given_NewValues_When_Update_Then_Changed()
  {
    Region region = new RegionBuilder().WithUniqueName("kanto").Build();
    region.ClearChanges();
    DateTime updatedOn = new(2026, 5, 6, 7, 8, 9, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    region.Update(
      new Optional<DisplayName>(new DisplayName("Kanto")),
      new Optional<Description>(new Description("A starting region.")),
      updatedOn,
      userId);

    Assert.Equal("Kanto", region.DisplayName?.Value);
    Assert.Equal("A starting region.", region.Description?.Value);
    Assert.Equal(updatedOn, region.UpdatedOn);
    Assert.Equal(userId, region.UpdatedBy);
    RegionUpdated updated = Assert.IsType<RegionUpdated>(Assert.Single(region.Changes));
    Assert.True(updated.HasChanges);
    Assert.Equal("Kanto", updated.DisplayName?.Value?.Value);
    Assert.Equal("A starting region.", updated.Description?.Value?.Value);

    region.ClearChanges();
    region.Update(new Optional<DisplayName>(null), new Optional<Description>(null));

    Assert.Null(region.DisplayName);
    Assert.Null(region.Description);
    RegionUpdated cleared = Assert.IsType<RegionUpdated>(Assert.Single(region.Changes));
    Assert.Null(cleared.DisplayName?.Value);
    Assert.Null(cleared.Description?.Value);
  }

  [Fact(DisplayName = "Update: it should record only the fields that actually changed.")]
  public void Given_PartialChange_When_Update_Then_UnchangedFieldOmitted()
  {
    Region region = new RegionBuilder().WithUniqueName("kanto").Build();
    region.Update(new Optional<DisplayName>(new DisplayName("Kanto")), new Optional<Description>(new Description("Region.")));
    region.ClearChanges();

    region.Update(new Optional<DisplayName>(new DisplayName("Kanto")), new Optional<Description>(new Description("Updated region.")));

    RegionUpdated updated = Assert.IsType<RegionUpdated>(Assert.Single(region.Changes));
    Assert.Null(updated.DisplayName);
    Assert.Equal("Updated region.", updated.Description?.Value?.Value);
    Assert.Equal("Kanto", region.DisplayName?.Value);
    Assert.Equal("Updated region.", region.Description?.Value);
  }

  [Fact(DisplayName = "Delete: it should delete the region and ignore a second deletion.")]
  public void Given_Region_When_Delete_Then_DeletedOnce()
  {
    Region region = new RegionBuilder().WithUniqueName("kanto").Build();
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
    Region original = new RegionBuilder().WithUniqueName("kanto").Build();
    original.Update(new Optional<DisplayName>(new DisplayName("Kanto")), new Optional<Description>(new Description("Region.")));
    original.SetUniqueName(new UniqueName("johto"));
    original.Delete();

    Region restored = new();
    restored.LoadFromChanges(original.Id.StreamId, original.Changes);

    Assert.Equal(original.Id, restored.Id);
    Assert.Equal(original.WorldId, restored.WorldId);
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
    WorldId worldId = WorldId.NewId();
    Guid id = _faker.Random.Guid();
    Region left = new RegionBuilder().WithWorldId(worldId).WithId(id).WithUniqueName("left").Build();
    Region right = new RegionBuilder().WithWorldId(worldId).WithId(id).WithUniqueName("right").Build();
    left.Update(new Optional<DisplayName>(new DisplayName("Left Region")));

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
