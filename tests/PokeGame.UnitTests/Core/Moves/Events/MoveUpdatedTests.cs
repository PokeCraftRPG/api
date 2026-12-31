namespace PokeGame.Core.Moves.Events;

[Trait(Traits.Category, Categories.Unit)]
public class MoveUpdatedTests
{
  [Fact(DisplayName = "HasChanges: it should be false when no optional is present.")]
  public void Given_NoOptional_When_HasChanges_Then_False()
  {
    MoveUpdated updated = new(DisplayName: null, Description: null, Accuracy: null, Power: null, PowerPoints: null);

    Assert.False(updated.HasChanges);
  }

  [Fact(DisplayName = "HasChanges: it should be true when the display name is present.")]
  public void Given_DisplayName_When_HasChanges_Then_True()
  {
    MoveUpdated updated = new(new Optional<DisplayName>(new DisplayName("Tackle")), Description: null, Accuracy: null, Power: null, PowerPoints: null);

    Assert.True(updated.HasChanges);
  }

  [Fact(DisplayName = "HasChanges: it should be true when the description is present, including an explicit clear.")]
  public void Given_ClearedDescription_When_HasChanges_Then_True()
  {
    MoveUpdated updated = new(DisplayName: null, new Optional<Description>(null), Accuracy: null, Power: null, PowerPoints: null);

    Assert.True(updated.HasChanges);
    Assert.Null(updated.Description?.Value);
  }

  [Fact(DisplayName = "HasChanges: it should be true when accuracy is present.")]
  public void Given_Accuracy_When_HasChanges_Then_True()
  {
    MoveUpdated updated = new(DisplayName: null, Description: null, new Optional<Accuracy>(new Accuracy(100)), Power: null, PowerPoints: null);

    Assert.True(updated.HasChanges);
    Assert.Equal((byte)100, updated.Accuracy?.Value?.Value);
  }

  [Fact(DisplayName = "HasChanges: it should be true when power is present, including an explicit clear.")]
  public void Given_ClearedPower_When_HasChanges_Then_True()
  {
    MoveUpdated updated = new(DisplayName: null, Description: null, Accuracy: null, new Optional<Power>(null), PowerPoints: null);

    Assert.True(updated.HasChanges);
    Assert.Null(updated.Power?.Value);
  }

  [Fact(DisplayName = "HasChanges: it should be true when power points are present.")]
  public void Given_PowerPoints_When_HasChanges_Then_True()
  {
    MoveUpdated updated = new(DisplayName: null, Description: null, Accuracy: null, Power: null, new Optional<PowerPoints>(new PowerPoints(35)));

    Assert.True(updated.HasChanges);
    Assert.Equal((byte)35, updated.PowerPoints?.Value?.Value);
  }
}
