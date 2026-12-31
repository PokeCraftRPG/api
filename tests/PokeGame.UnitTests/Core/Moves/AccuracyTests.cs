using FluentValidation;

namespace PokeGame.Core.Moves;

[Trait(Traits.Category, Categories.Unit)]
public class AccuracyTests
{
  [Fact(DisplayName = "It should store a valid accuracy and compare it.")]
  public void Given_ValidValue_When_ctor_Then_Stored()
  {
    Accuracy accuracy = new(85);
    Accuracy same = new(85);
    Accuracy other = new(100);

    Assert.Equal((byte)85, accuracy.Value);
    Assert.Equal("85", accuracy.ToString());
    Assert.Equal(accuracy, same);
    Assert.Equal(accuracy.GetHashCode(), same.GetHashCode());
    Assert.NotEqual(accuracy, other);
    Assert.False(accuracy.Equals(accuracy.Value));
    Assert.False(accuracy.Equals(null));
  }

  [Theory(DisplayName = "It should accept the inclusive accuracy bounds.")]
  [InlineData(Accuracy.MinimumValue)]
  [InlineData(Accuracy.MaximumValue)]
  public void Given_Boundary_When_ctor_Then_Created(byte value)
  {
    Accuracy accuracy = new(value);

    Assert.Equal(value, accuracy.Value);
  }

  [Theory(DisplayName = "It should reject an accuracy outside the inclusive bounds.")]
  [InlineData((byte)0)]
  [InlineData((byte)101)]
  [InlineData(byte.MaxValue)]
  public void Given_OutOfRange_When_ctor_Then_ValidationException(byte value)
  {
    ValidationException exception = Assert.Throws<ValidationException>(() => new Accuracy(value));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "InclusiveBetweenValidator");
  }
}
