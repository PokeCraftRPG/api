using Bogus;
using PokeGame.Builders;
using PokeGame.Core.Abilities.Events;
using PokeGame.Core.Worlds;

namespace PokeGame.Core.Abilities;

[Trait(Traits.Category, Categories.Unit)]
public class AbilityTests
{
  private readonly Faker _faker = new();

  [Fact(DisplayName = "It should construct an ability from its id and key.")]
  public void Given_Arguments_When_ctor_Then_Ability()
  {
    World world = new WorldBuilder().WithKey("kanto").Build();
    AbilityId id = AbilityId.NewId(world.Id);
    DateTime createdOn = new(2026, 2, 3, 4, 5, 6, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    Ability ability = new(id, new Key("  overgrow  "), createdOn, userId);

    Assert.Equal(id, ability.Id);
    Assert.Equal(world.Id, ability.WorldId);
    Assert.Equal(id.EntityId, ability.EntityId);
    Assert.Equal("overgrow", ability.Key.Value);
    Assert.Null(ability.Name);
    Assert.Null(ability.Description);
    Assert.Equal(1, ability.Version);
    Assert.Equal(createdOn, ability.CreatedOn);
    Assert.Equal(userId, ability.CreatedBy);
    Assert.False(ability.IsDeleted);

    EntityKey entity = ability.GetEntityKey();
    Assert.Equal(Ability.EntityType, entity.Type);
    Assert.Equal(id.EntityId, entity.Id);
    Assert.Equal(world.Id, entity.WorldId);

    AbilityCreated created = Assert.IsType<AbilityCreated>(Assert.Single(ability.Changes));
    Assert.Equal("overgrow", created.Key.Value);
  }

  [Fact(DisplayName = "It should generate an identifier and leave the actor empty when none is supplied.")]
  public void Given_Defaults_When_ctor_Then_GeneratedIdAndEmptyActor()
  {
    Ability ability = new AbilityBuilder().WithKey("defaults").Build();

    Assert.NotEqual(Guid.Empty, ability.EntityId);
    Assert.Equal("defaults", ability.Key.Value);
    Assert.Equal(ability.WorldId, ability.GetEntityKey().WorldId);
    Assert.Null(ability.CreatedBy);
  }

  [Fact(DisplayName = "It should throw when reading the key before initialization.")]
  public void Given_Uninitialized_When_AccessingKey_Then_InvalidOperationException()
  {
    Ability ability = new();

    Assert.Throws<InvalidOperationException>(() => ability.Key);
  }

  [Fact(DisplayName = "SetKey: it should ignore a value that is unchanged.")]
  public void Given_SameKey_When_SetKey_Then_Ignored()
  {
    Ability ability = new AbilityBuilder().WithKey("overgrow").Build();
    ability.ClearChanges();

    ability.SetKey(new Key("  overgrow  "));

    Assert.False(ability.HasChanges);
    Assert.Equal("overgrow", ability.Key.Value);
  }

  [Fact(DisplayName = "SetKey: it should change the key and record an event.")]
  public void Given_NewKey_When_SetKey_Then_Changed()
  {
    Ability ability = new AbilityBuilder().WithKey("overgrow").Build();
    ability.ClearChanges();
    DateTime changedOn = new(2026, 4, 5, 6, 7, 8, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    ability.SetKey(new Key("chlorophyll"), changedOn, userId);

    Assert.Equal("chlorophyll", ability.Key.Value);
    Assert.Equal(changedOn, ability.UpdatedOn);
    Assert.Equal(userId, ability.UpdatedBy);
    AbilityKeyChanged changed = Assert.IsType<AbilityKeyChanged>(Assert.Single(ability.Changes));
    Assert.Equal("chlorophyll", changed.Key.Value);
  }

  [Fact(DisplayName = "Rename: it should ignore a value that is unchanged, including an already empty name.")]
  public void Given_SameName_When_Rename_Then_Ignored()
  {
    Ability ability = new AbilityBuilder().WithKey("overgrow").Build();
    ability.ClearChanges();

    ability.Rename(null);
    Assert.False(ability.HasChanges);
    Assert.Null(ability.Name);

    ability.Rename(new Name("Overgrow"));
    ability.ClearChanges();
    ability.Rename(new Name("  Overgrow  "));

    Assert.False(ability.HasChanges);
    Assert.Equal("Overgrow", ability.Name?.Value);
  }

  [Fact(DisplayName = "Rename: it should set, replace and clear the name and record an event.")]
  public void Given_NewName_When_Rename_Then_Changed()
  {
    Ability ability = new AbilityBuilder().WithKey("overgrow").Build();
    ability.ClearChanges();
    DateTime renamedOn = new(2026, 5, 6, 7, 8, 9, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    ability.Rename(new Name("Overgrow"), renamedOn, userId);

    Assert.Equal("Overgrow", ability.Name?.Value);
    Assert.Equal(renamedOn, ability.UpdatedOn);
    Assert.Equal(userId, ability.UpdatedBy);
    AbilityRenamed renamed = Assert.IsType<AbilityRenamed>(Assert.Single(ability.Changes));
    Assert.Equal("Overgrow", renamed.Name?.Value);

    ability.ClearChanges();
    ability.Rename(new Name("Chlorophyll"));

    Assert.Equal("Chlorophyll", ability.Name?.Value);
    AbilityRenamed replaced = Assert.IsType<AbilityRenamed>(Assert.Single(ability.Changes));
    Assert.Equal("Chlorophyll", replaced.Name?.Value);

    ability.ClearChanges();
    ability.Rename(null);

    Assert.Null(ability.Name);
    AbilityRenamed cleared = Assert.IsType<AbilityRenamed>(Assert.Single(ability.Changes));
    Assert.Null(cleared.Name);
  }

  [Fact(DisplayName = "Describe: it should ignore a value that is unchanged, including an already empty description.")]
  public void Given_SameDescription_When_Describe_Then_Ignored()
  {
    Ability ability = new AbilityBuilder().WithKey("overgrow").Build();
    ability.ClearChanges();

    ability.Describe(null);
    Assert.False(ability.HasChanges);
    Assert.Null(ability.Description);

    ability.Describe(new Description("Restores HP in sunlight."));
    ability.ClearChanges();
    ability.Describe(new Description("  Restores HP in sunlight.  "));

    Assert.False(ability.HasChanges);
    Assert.Equal("Restores HP in sunlight.", ability.Description?.Value);
  }

  [Fact(DisplayName = "Describe: it should set, replace and clear the description and record an event.")]
  public void Given_NewDescription_When_Describe_Then_Changed()
  {
    Ability ability = new AbilityBuilder().WithKey("overgrow").Build();
    ability.ClearChanges();
    DateTime describedOn = new(2026, 5, 6, 7, 8, 9, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    ability.Describe(new Description("Restores HP in sunlight."), describedOn, userId);

    Assert.Equal("Restores HP in sunlight.", ability.Description?.Value);
    Assert.Equal(describedOn, ability.UpdatedOn);
    Assert.Equal(userId, ability.UpdatedBy);
    AbilityDescribed described = Assert.IsType<AbilityDescribed>(Assert.Single(ability.Changes));
    Assert.Equal("Restores HP in sunlight.", described.Description?.Value);

    ability.ClearChanges();
    ability.Describe(new Description("Updated grass."));

    Assert.Equal("Updated grass.", ability.Description?.Value);
    AbilityDescribed replaced = Assert.IsType<AbilityDescribed>(Assert.Single(ability.Changes));
    Assert.Equal("Updated grass.", replaced.Description?.Value);

    ability.ClearChanges();
    ability.Describe(null);

    Assert.Null(ability.Description);
    AbilityDescribed cleared = Assert.IsType<AbilityDescribed>(Assert.Single(ability.Changes));
    Assert.Null(cleared.Description);
  }

  [Fact(DisplayName = "Delete: it should delete the ability and ignore a second deletion.")]
  public void Given_Ability_When_Delete_Then_DeletedOnce()
  {
    Ability ability = new AbilityBuilder().WithKey("overgrow").Build();
    ability.ClearChanges();
    DateTime deletedOn = new(2026, 6, 7, 8, 9, 10, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    ability.Delete(deletedOn, userId);

    Assert.True(ability.IsDeleted);
    Assert.Equal(deletedOn, ability.UpdatedOn);
    Assert.Equal(userId, ability.UpdatedBy);
    Assert.IsType<AbilityDeleted>(Assert.Single(ability.Changes));

    ability.ClearChanges();
    ability.Delete();
    Assert.Empty(ability.Changes);
    Assert.True(ability.IsDeleted);
  }

  [Fact(DisplayName = "LoadFromChanges: it should restore an ability from its event history.")]
  public void Given_History_When_LoadFromChanges_Then_StateRestored()
  {
    Ability original = new AbilityBuilder().WithKey("overgrow").Build();
    original.Rename(new Name("Overgrow"));
    original.Describe(new Description("Grass."));
    original.SetKey(new Key("chlorophyll"));
    original.Delete();

    Ability restored = new();
    restored.LoadFromChanges(original.Id.StreamId, original.Changes);

    Assert.Equal(original.Id, restored.Id);
    Assert.Equal(original.WorldId, restored.WorldId);
    Assert.Equal("chlorophyll", restored.Key.Value);
    Assert.Equal("Overgrow", restored.Name?.Value);
    Assert.Equal("Grass.", restored.Description?.Value);
    Assert.True(restored.IsDeleted);
    Assert.Equal(original.Version, restored.Version);
    Assert.False(restored.HasChanges);
  }

  [Fact(DisplayName = "Equals/GetHashCode/ToString: it should compare by identifier and prefer the name.")]
  public void Given_SameId_When_Equals_Then_True()
  {
    WorldId worldId = WorldId.NewId();
    Guid id = _faker.Random.Guid();
    Ability left = new AbilityBuilder().WithWorldId(worldId).WithId(id).WithKey("left").Build();
    Ability right = new AbilityBuilder().WithWorldId(worldId).WithId(id).WithKey("right").Build();
    left.Rename(new Name("Left Ability"));

    Assert.True(left.Equals(right));
    Assert.Equal(left.GetHashCode(), right.GetHashCode());
    Assert.StartsWith("Left Ability | ", left.ToString());
    Assert.Contains(left.Id.ToString(), left.ToString());
    Assert.StartsWith("right | ", right.ToString());
    Assert.False(left.Equals(new AbilityBuilder().WithWorldId(worldId).Build()));
    Assert.False(left.Equals(new AbilityBuilder().WithId(id).Build()));
    Assert.False(left.Equals(null));
  }
}
