using FluentValidation;
using PokeGame.Builders;
using PokeGame.Core.Abilities;
using PokeGame.Core.Worlds;

namespace PokeGame.Core.Forms;

[Trait(Traits.Category, Categories.Unit)]
public class FormAbilitiesTests
{
  [Fact(DisplayName = "It should store a primary ability and compare equal instances.")]
  public void Given_PrimaryAbility_When_ctor_Then_Stored()
  {
    WorldId worldId = WorldId.NewId();
    AbilityId primaryId = AbilityId.NewId(worldId);
    FormAbilities abilities = new(primaryId);
    FormAbilities same = new(primaryId);
    FormAbilities other = new(AbilityId.NewId(worldId));

    Assert.Equal(primaryId, abilities.PrimaryId);
    Assert.Null(abilities.SecondaryId);
    Assert.Null(abilities.HiddenId);
    Assert.Equal(abilities, same);
    Assert.Equal(abilities.GetHashCode(), same.GetHashCode());
    Assert.NotEqual(abilities, other);
  }

  [Fact(DisplayName = "It should store distinct secondary and hidden abilities.")]
  public void Given_AllAbilities_When_ctor_Then_Stored()
  {
    WorldId worldId = WorldId.NewId();
    AbilityId primaryId = AbilityId.NewId(worldId);
    AbilityId secondaryId = AbilityId.NewId(worldId);
    AbilityId hiddenId = AbilityId.NewId(worldId);

    FormAbilities abilities = new(primaryId, secondaryId, hiddenId);

    Assert.Equal(primaryId, abilities.PrimaryId);
    Assert.Equal(secondaryId, abilities.SecondaryId);
    Assert.Equal(hiddenId, abilities.HiddenId);
  }

  [Fact(DisplayName = "It should allow a hidden ability without a secondary ability.")]
  public void Given_HiddenWithoutSecondary_When_ctor_Then_Stored()
  {
    WorldId worldId = WorldId.NewId();
    AbilityId primaryId = AbilityId.NewId(worldId);
    AbilityId hiddenId = AbilityId.NewId(worldId);

    FormAbilities abilities = new(primaryId, hiddenId: hiddenId);

    Assert.Equal(primaryId, abilities.PrimaryId);
    Assert.Null(abilities.SecondaryId);
    Assert.Equal(hiddenId, abilities.HiddenId);
  }

  [Fact(DisplayName = "Create: it should copy ability identifiers from ability entities.")]
  public void Given_Abilities_When_Create_Then_Copied()
  {
    World world = new WorldBuilder().WithKey("kanto").Build();
    Ability primary = new AbilityBuilder().WithWorld(world).WithKey("static").Build();
    Ability secondary = new AbilityBuilder().WithWorld(world).WithKey("lightning-rod").Build();
    Ability hidden = new AbilityBuilder().WithWorld(world).WithKey("surge-surfer").Build();

    FormAbilities abilities = FormAbilities.Create(primary, secondary, hidden);
    FormAbilities primaryOnly = FormAbilities.Create(primary);

    Assert.Equal(primary.Id, abilities.PrimaryId);
    Assert.Equal(secondary.Id, abilities.SecondaryId);
    Assert.Equal(hidden.Id, abilities.HiddenId);
    Assert.Equal(primary.Id, primaryOnly.PrimaryId);
    Assert.Null(primaryOnly.SecondaryId);
    Assert.Null(primaryOnly.HiddenId);
  }

  [Theory(DisplayName = "It should reject duplicate abilities.")]
  [InlineData("secondary")]
  [InlineData("hidden")]
  [InlineData("secondary-hidden")]
  public void Given_DuplicateAbilities_When_ctor_Then_ValidationException(string duplicate)
  {
    WorldId worldId = WorldId.NewId();
    AbilityId primaryId = AbilityId.NewId(worldId);
    AbilityId otherId = AbilityId.NewId(worldId);

    Action construct = duplicate switch
    {
      "secondary" => () => new FormAbilities(primaryId, primaryId),
      "hidden" => () => new FormAbilities(primaryId, hiddenId: primaryId),
      _ => () => new FormAbilities(primaryId, otherId, otherId)
    };

    ValidationException exception = Assert.Throws<ValidationException>(construct);

    Assert.Contains(exception.Errors, error => error.ErrorCode == "FormAbilitiesValidator");
  }

  [Fact(DisplayName = "Create: it should reject duplicate ability entities.")]
  public void Given_DuplicateAbilities_When_Create_Then_ValidationException()
  {
    Ability primary = new AbilityBuilder().WithKey("static").Build();

    ValidationException exception = Assert.Throws<ValidationException>(() => FormAbilities.Create(primary, primary));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "FormAbilitiesValidator");
  }
}
