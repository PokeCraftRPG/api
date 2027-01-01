using Bogus;
using PokeGame.Builders;
using PokeGame.Core.Varieties.Events;
using PokeGame.Core.Worlds;

namespace PokeGame.Core.Varieties;

[Trait(Traits.Category, Categories.Unit)]
public class VarietyTests
{
  private readonly Faker _faker = new();

  [Fact(DisplayName = "It should construct a variety from its id and key.")]
  public void Given_Arguments_When_ctor_Then_Variety()
  {
    World world = new WorldBuilder().WithKey("kanto").Build();
    VarietyId id = VarietyId.NewId(world.Id);
    DateTime createdOn = new(2026, 2, 3, 4, 5, 6, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    Variety variety = new(id, new Key("  pikachu  "), createdOn, userId);

    Assert.Equal(id, variety.Id);
    Assert.Equal(world.Id, variety.WorldId);
    Assert.Equal(id.EntityId, variety.EntityId);
    Assert.Equal("pikachu", variety.Key.Value);
    Assert.Null(variety.Name);
    Assert.Null(variety.Description);
    Assert.Equal(1, variety.Version);
    Assert.Equal(createdOn, variety.CreatedOn);
    Assert.Equal(userId, variety.CreatedBy);
    Assert.False(variety.IsDeleted);

    EntityKey entity = variety.GetEntityKey();
    Assert.Equal(Variety.EntityType, entity.Type);
    Assert.Equal(id.EntityId, entity.Id);
    Assert.Equal(world.Id, entity.WorldId);

    VarietyCreated created = Assert.IsType<VarietyCreated>(Assert.Single(variety.Changes));
    Assert.Equal("pikachu", created.Key.Value);
  }

  [Fact(DisplayName = "It should generate an identifier and leave the actor empty when none is supplied.")]
  public void Given_Defaults_When_ctor_Then_GeneratedIdAndEmptyActor()
  {
    Variety variety = new VarietyBuilder().WithKey("defaults").Build();

    Assert.NotEqual(Guid.Empty, variety.EntityId);
    Assert.Equal("defaults", variety.Key.Value);
    Assert.Equal(variety.WorldId, variety.GetEntityKey().WorldId);
    Assert.Null(variety.CreatedBy);
  }

  [Fact(DisplayName = "It should throw when reading the key before initialization.")]
  public void Given_Uninitialized_When_AccessingKey_Then_InvalidOperationException()
  {
    Variety variety = new();

    Assert.Throws<InvalidOperationException>(() => variety.Key);
  }

  [Fact(DisplayName = "SetKey: it should ignore a value that is unchanged.")]
  public void Given_SameKey_When_SetKey_Then_Ignored()
  {
    Variety variety = new VarietyBuilder().WithKey("pikachu").Build();
    variety.ClearChanges();

    variety.SetKey(new Key("  pikachu  "));

    Assert.False(variety.HasChanges);
    Assert.Equal("pikachu", variety.Key.Value);
  }

  [Fact(DisplayName = "SetKey: it should change the key and record an event.")]
  public void Given_NewKey_When_SetKey_Then_Changed()
  {
    Variety variety = new VarietyBuilder().WithKey("pikachu").Build();
    variety.ClearChanges();
    DateTime changedOn = new(2026, 4, 5, 6, 7, 8, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    variety.SetKey(new Key("raichu"), changedOn, userId);

    Assert.Equal("raichu", variety.Key.Value);
    Assert.Equal(changedOn, variety.UpdatedOn);
    Assert.Equal(userId, variety.UpdatedBy);
    VarietyKeyChanged changed = Assert.IsType<VarietyKeyChanged>(Assert.Single(variety.Changes));
    Assert.Equal("raichu", changed.Key.Value);
  }

  [Fact(DisplayName = "Rename: it should ignore a value that is unchanged, including an already empty name.")]
  public void Given_SameName_When_Rename_Then_Ignored()
  {
    Variety variety = new VarietyBuilder().WithKey("pikachu").Build();
    variety.ClearChanges();

    variety.Rename(null);
    Assert.False(variety.HasChanges);
    Assert.Null(variety.Name);

    variety.Rename(new Name("Pikachu"));
    variety.ClearChanges();
    variety.Rename(new Name("  Pikachu  "));

    Assert.False(variety.HasChanges);
    Assert.Equal("Pikachu", variety.Name?.Value);
  }

  [Fact(DisplayName = "Rename: it should set, replace and clear the name and record an event.")]
  public void Given_NewName_When_Rename_Then_Changed()
  {
    Variety variety = new VarietyBuilder().WithKey("pikachu").Build();
    variety.ClearChanges();
    DateTime renamedOn = new(2026, 5, 6, 7, 8, 9, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    variety.Rename(new Name("Pikachu"), renamedOn, userId);

    Assert.Equal("Pikachu", variety.Name?.Value);
    Assert.Equal(renamedOn, variety.UpdatedOn);
    Assert.Equal(userId, variety.UpdatedBy);
    VarietyRenamed renamed = Assert.IsType<VarietyRenamed>(Assert.Single(variety.Changes));
    Assert.Equal("Pikachu", renamed.Name?.Value);

    variety.ClearChanges();
    variety.Rename(new Name("Raichu"));

    Assert.Equal("Raichu", variety.Name?.Value);
    VarietyRenamed replaced = Assert.IsType<VarietyRenamed>(Assert.Single(variety.Changes));
    Assert.Equal("Raichu", replaced.Name?.Value);

    variety.ClearChanges();
    variety.Rename(null);

    Assert.Null(variety.Name);
    VarietyRenamed cleared = Assert.IsType<VarietyRenamed>(Assert.Single(variety.Changes));
    Assert.Null(cleared.Name);
  }

  [Fact(DisplayName = "Describe: it should ignore a value that is unchanged, including an already empty description.")]
  public void Given_SameDescription_When_Describe_Then_Ignored()
  {
    Variety variety = new VarietyBuilder().WithKey("pikachu").Build();
    variety.ClearChanges();

    variety.Describe(null);
    Assert.False(variety.HasChanges);
    Assert.Null(variety.Description);

    variety.Describe(new Description("A starting variety."));
    variety.ClearChanges();
    variety.Describe(new Description("  A starting variety.  "));

    Assert.False(variety.HasChanges);
    Assert.Equal("A starting variety.", variety.Description?.Value);
  }

  [Fact(DisplayName = "Describe: it should set, replace and clear the description and record an event.")]
  public void Given_NewDescription_When_Describe_Then_Changed()
  {
    Variety variety = new VarietyBuilder().WithKey("pikachu").Build();
    variety.ClearChanges();
    DateTime describedOn = new(2026, 5, 6, 7, 8, 9, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    variety.Describe(new Description("A starting variety."), describedOn, userId);

    Assert.Equal("A starting variety.", variety.Description?.Value);
    Assert.Equal(describedOn, variety.UpdatedOn);
    Assert.Equal(userId, variety.UpdatedBy);
    VarietyDescribed described = Assert.IsType<VarietyDescribed>(Assert.Single(variety.Changes));
    Assert.Equal("A starting variety.", described.Description?.Value);

    variety.ClearChanges();
    variety.Describe(new Description("Updated variety."));

    Assert.Equal("Updated variety.", variety.Description?.Value);
    VarietyDescribed replaced = Assert.IsType<VarietyDescribed>(Assert.Single(variety.Changes));
    Assert.Equal("Updated variety.", replaced.Description?.Value);

    variety.ClearChanges();
    variety.Describe(null);

    Assert.Null(variety.Description);
    VarietyDescribed cleared = Assert.IsType<VarietyDescribed>(Assert.Single(variety.Changes));
    Assert.Null(cleared.Description);
  }

  [Fact(DisplayName = "Delete: it should delete the variety and ignore a second deletion.")]
  public void Given_Variety_When_Delete_Then_DeletedOnce()
  {
    Variety variety = new VarietyBuilder().WithKey("pikachu").Build();
    variety.ClearChanges();
    DateTime deletedOn = new(2026, 6, 7, 8, 9, 10, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    variety.Delete(deletedOn, userId);

    Assert.True(variety.IsDeleted);
    Assert.Equal(deletedOn, variety.UpdatedOn);
    Assert.Equal(userId, variety.UpdatedBy);
    Assert.IsType<VarietyDeleted>(Assert.Single(variety.Changes));

    variety.ClearChanges();
    variety.Delete();
    Assert.Empty(variety.Changes);
    Assert.True(variety.IsDeleted);
  }

  [Fact(DisplayName = "LoadFromChanges: it should restore a variety from its event history.")]
  public void Given_History_When_LoadFromChanges_Then_StateRestored()
  {
    Variety original = new VarietyBuilder().WithKey("pikachu").Build();
    original.Rename(new Name("Pikachu"));
    original.Describe(new Description("Variety."));
    original.SetKey(new Key("raichu"));
    original.Delete();

    Variety restored = new();
    restored.LoadFromChanges(original.Id.StreamId, original.Changes);

    Assert.Equal(original.Id, restored.Id);
    Assert.Equal(original.WorldId, restored.WorldId);
    Assert.Equal("raichu", restored.Key.Value);
    Assert.Equal("Pikachu", restored.Name?.Value);
    Assert.Equal("Variety.", restored.Description?.Value);
    Assert.True(restored.IsDeleted);
    Assert.Equal(original.Version, restored.Version);
    Assert.False(restored.HasChanges);
  }

  [Fact(DisplayName = "Equals/GetHashCode/ToString: it should compare by identifier and prefer the name.")]
  public void Given_SameId_When_Equals_Then_True()
  {
    WorldId worldId = WorldId.NewId();
    Guid id = _faker.Random.Guid();
    Variety left = new VarietyBuilder().WithWorldId(worldId).WithId(id).WithKey("left").Build();
    Variety right = new VarietyBuilder().WithWorldId(worldId).WithId(id).WithKey("right").Build();
    left.Rename(new Name("Left Variety"));

    Assert.True(left.Equals(right));
    Assert.Equal(left.GetHashCode(), right.GetHashCode());
    Assert.StartsWith("Left Variety | ", left.ToString());
    Assert.Contains(left.Id.ToString(), left.ToString());
    Assert.StartsWith("right | ", right.ToString());
    Assert.False(left.Equals(new VarietyBuilder().WithWorldId(worldId).Build()));
    Assert.False(left.Equals(new VarietyBuilder().WithId(id).Build()));
    Assert.False(left.Equals(null));
  }
}
