namespace PokeGame.Core.Abilities.Events;

[Trait(Traits.Category, Categories.Unit)]
public class AbilityUpdatedTests
{
  [Fact(DisplayName = "HasChanges: it should be false when no optional is present.")]
  public void Given_NoOptional_When_HasChanges_Then_False()
  {
    AbilityUpdated updated = new(Name: null, Description: null);

    Assert.False(updated.HasChanges);
  }

  [Fact(DisplayName = "HasChanges: it should be true when the name is present.")]
  public void Given_Name_When_HasChanges_Then_True()
  {
    AbilityUpdated updated = new(new Optional<Name>(new Name("Overgrow")), Description: null);

    Assert.True(updated.HasChanges);
  }

  [Fact(DisplayName = "HasChanges: it should be true when the description is present, including an explicit clear.")]
  public void Given_ClearedDescription_When_HasChanges_Then_True()
  {
    AbilityUpdated updated = new(Name: null, new Optional<Description>(null));

    Assert.True(updated.HasChanges);
    Assert.Null(updated.Description?.Value);
  }
}
