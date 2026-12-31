namespace PokeGame.Core.Abilities.Events;

[Trait(Traits.Category, Categories.Unit)]
public class AbilityUpdatedTests
{
  [Fact(DisplayName = "HasChanges: it should be false when no optional is present.")]
  public void Given_NoOptional_When_HasChanges_Then_False()
  {
    AbilityUpdated updated = new(DisplayName: null, Description: null);

    Assert.False(updated.HasChanges);
  }

  [Fact(DisplayName = "HasChanges: it should be true when the display name is present.")]
  public void Given_DisplayName_When_HasChanges_Then_True()
  {
    AbilityUpdated updated = new(new Optional<DisplayName>(new DisplayName("Overgrow")), Description: null);

    Assert.True(updated.HasChanges);
  }

  [Fact(DisplayName = "HasChanges: it should be true when the description is present, including an explicit clear.")]
  public void Given_ClearedDescription_When_HasChanges_Then_True()
  {
    AbilityUpdated updated = new(DisplayName: null, new Optional<Description>(null));

    Assert.True(updated.HasChanges);
    Assert.Null(updated.Description?.Value);
  }
}
