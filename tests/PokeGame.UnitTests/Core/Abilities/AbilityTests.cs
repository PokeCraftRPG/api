using Bogus;
using PokeGame.Builders;
using PokeGame.Core.Abilities.Events;
using PokeGame.Core.Worlds;

namespace PokeGame.Core.Abilities;

[Trait(Traits.Category, Categories.Unit)]
public class AbilityTests
{
  private readonly Faker _faker = new();

  [Fact(DisplayName = "It should construct an ability from its id and unique name.")]
  public void Given_Arguments_When_ctor_Then_Ability()
  {
    World world = new WorldBuilder().WithUniqueName("kanto").Build();
    AbilityId id = AbilityId.NewId(world.Id);
    DateTime createdOn = new(2026, 2, 3, 4, 5, 6, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    Ability ability = new(id, new UniqueName("  overgrow  "), createdOn, userId);

    Assert.Equal(id, ability.Id);
    Assert.Equal(world.Id, ability.WorldId);
    Assert.Equal(id.EntityId, ability.EntityId);
    Assert.Equal("overgrow", ability.UniqueName.Value);
    Assert.Null(ability.DisplayName);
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
    Assert.Equal("overgrow", created.UniqueName.Value);
  }

  [Fact(DisplayName = "It should generate an identifier and leave the actor empty when none is supplied.")]
  public void Given_Defaults_When_ctor_Then_GeneratedIdAndEmptyActor()
  {
    Ability ability = new AbilityBuilder().WithUniqueName("defaults").Build();

    Assert.NotEqual(Guid.Empty, ability.EntityId);
    Assert.Equal("defaults", ability.UniqueName.Value);
    Assert.Equal(ability.WorldId, ability.GetEntityKey().WorldId);
    Assert.Null(ability.CreatedBy);
  }

  [Fact(DisplayName = "It should throw when reading the unique name before initialization.")]
  public void Given_Uninitialized_When_AccessingUniqueName_Then_InvalidOperationException()
  {
    Ability ability = new();

    Assert.Throws<InvalidOperationException>(() => ability.UniqueName);
  }

  [Fact(DisplayName = "SetUniqueName: it should ignore a value that is unchanged.")]
  public void Given_SameUniqueName_When_SetUniqueName_Then_Ignored()
  {
    Ability ability = new AbilityBuilder().WithUniqueName("overgrow").Build();
    ability.ClearChanges();

    ability.SetUniqueName(new UniqueName("  overgrow  "));

    Assert.False(ability.HasChanges);
    Assert.Equal("overgrow", ability.UniqueName.Value);
  }

  [Fact(DisplayName = "SetUniqueName: it should change the unique name and record an event.")]
  public void Given_NewUniqueName_When_SetUniqueName_Then_Changed()
  {
    Ability ability = new AbilityBuilder().WithUniqueName("overgrow").Build();
    ability.ClearChanges();
    DateTime changedOn = new(2026, 4, 5, 6, 7, 8, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    ability.SetUniqueName(new UniqueName("chlorophyll"), changedOn, userId);

    Assert.Equal("chlorophyll", ability.UniqueName.Value);
    Assert.Equal(changedOn, ability.UpdatedOn);
    Assert.Equal(userId, ability.UpdatedBy);
    AbilityUniqueNameChanged changed = Assert.IsType<AbilityUniqueNameChanged>(Assert.Single(ability.Changes));
    Assert.Equal("chlorophyll", changed.UniqueName.Value);
  }

  [Fact(DisplayName = "Update: it should ignore absent optionals and identical values.")]
  public void Given_NoMeaningfulChanges_When_Update_Then_Ignored()
  {
    Ability ability = new AbilityBuilder().WithUniqueName("overgrow").Build();
    ability.Update(new Optional<DisplayName>(new DisplayName("Overgrow")), description: null);
    ability.ClearChanges();

    ability.Update(displayName: null, description: null);
    ability.Update(new Optional<DisplayName>(new DisplayName("Overgrow")), description: null);

    Assert.False(ability.HasChanges);
    Assert.Equal("Overgrow", ability.DisplayName?.Value);
  }

  [Fact(DisplayName = "Update: it should ignore an explicit clear when the field is already empty.")]
  public void Given_EmptyFields_When_Clearing_Then_Ignored()
  {
    Ability ability = new AbilityBuilder().WithUniqueName("overgrow").Build();
    ability.ClearChanges();

    ability.Update(new Optional<DisplayName>(null), new Optional<Description>(null));

    Assert.False(ability.HasChanges);
    Assert.Null(ability.DisplayName);
    Assert.Null(ability.Description);
  }

  [Fact(DisplayName = "Update: it should set, replace and clear the display name and description.")]
  public void Given_NewValues_When_Update_Then_Changed()
  {
    Ability ability = new AbilityBuilder().WithUniqueName("overgrow").Build();
    ability.ClearChanges();
    DateTime updatedOn = new(2026, 5, 6, 7, 8, 9, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    ability.Update(
      new Optional<DisplayName>(new DisplayName("Overgrow")),
      new Optional<Description>(new Description("Restores HP in sunlight.")),
      updatedOn,
      userId);

    Assert.Equal("Overgrow", ability.DisplayName?.Value);
    Assert.Equal("Restores HP in sunlight.", ability.Description?.Value);
    Assert.Equal(updatedOn, ability.UpdatedOn);
    Assert.Equal(userId, ability.UpdatedBy);
    AbilityUpdated updated = Assert.IsType<AbilityUpdated>(Assert.Single(ability.Changes));
    Assert.True(updated.HasChanges);
    Assert.Equal("Overgrow", updated.DisplayName?.Value?.Value);
    Assert.Equal("Restores HP in sunlight.", updated.Description?.Value?.Value);

    ability.ClearChanges();
    ability.Update(new Optional<DisplayName>(null), new Optional<Description>(null));

    Assert.Null(ability.DisplayName);
    Assert.Null(ability.Description);
    AbilityUpdated cleared = Assert.IsType<AbilityUpdated>(Assert.Single(ability.Changes));
    Assert.Null(cleared.DisplayName?.Value);
    Assert.Null(cleared.Description?.Value);
  }

  [Fact(DisplayName = "Update: it should record only the fields that actually changed.")]
  public void Given_PartialChange_When_Update_Then_UnchangedFieldOmitted()
  {
    Ability ability = new AbilityBuilder().WithUniqueName("overgrow").Build();
    ability.Update(new Optional<DisplayName>(new DisplayName("Overgrow")), new Optional<Description>(new Description("Grass.")));
    ability.ClearChanges();

    ability.Update(new Optional<DisplayName>(new DisplayName("Overgrow")), new Optional<Description>(new Description("Updated grass.")));

    AbilityUpdated updated = Assert.IsType<AbilityUpdated>(Assert.Single(ability.Changes));
    Assert.Null(updated.DisplayName);
    Assert.Equal("Updated grass.", updated.Description?.Value?.Value);
    Assert.Equal("Overgrow", ability.DisplayName?.Value);
    Assert.Equal("Updated grass.", ability.Description?.Value);
  }

  [Fact(DisplayName = "Delete: it should delete the ability and ignore a second deletion.")]
  public void Given_Ability_When_Delete_Then_DeletedOnce()
  {
    Ability ability = new AbilityBuilder().WithUniqueName("overgrow").Build();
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
    Ability original = new AbilityBuilder().WithUniqueName("overgrow").Build();
    original.Update(new Optional<DisplayName>(new DisplayName("Overgrow")), new Optional<Description>(new Description("Grass.")));
    original.SetUniqueName(new UniqueName("chlorophyll"));
    original.Delete();

    Ability restored = new();
    restored.LoadFromChanges(original.Id.StreamId, original.Changes);

    Assert.Equal(original.Id, restored.Id);
    Assert.Equal(original.WorldId, restored.WorldId);
    Assert.Equal("chlorophyll", restored.UniqueName.Value);
    Assert.Equal("Overgrow", restored.DisplayName?.Value);
    Assert.Equal("Grass.", restored.Description?.Value);
    Assert.True(restored.IsDeleted);
    Assert.Equal(original.Version, restored.Version);
    Assert.False(restored.HasChanges);
  }

  [Fact(DisplayName = "Equals/GetHashCode/ToString: it should compare by identifier and prefer the display name.")]
  public void Given_SameId_When_Equals_Then_True()
  {
    WorldId worldId = WorldId.NewId();
    Guid id = _faker.Random.Guid();
    Ability left = new AbilityBuilder().WithWorldId(worldId).WithId(id).WithUniqueName("left").Build();
    Ability right = new AbilityBuilder().WithWorldId(worldId).WithId(id).WithUniqueName("right").Build();
    left.Update(new Optional<DisplayName>(new DisplayName("Left Ability")));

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
