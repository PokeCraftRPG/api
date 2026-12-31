using FluentValidation;

namespace PokeGame.Core.Moves;

[Trait(Traits.Category, Categories.Unit)]
public class PowerPointsTests
{
  [Fact(DisplayName = "It should store valid power points and compare them.")]
  public void Given_ValidValue_When_ctor_Then_Stored()
  {
    PowerPoints powerPoints = new(35);
    PowerPoints same = new(35);
    PowerPoints other = new(20);

    Assert.Equal((byte)35, powerPoints.Value);
    Assert.Equal("35", powerPoints.ToString());
    Assert.Equal(powerPoints, same);
    Assert.Equal(powerPoints.GetHashCode(), same.GetHashCode());
    Assert.NotEqual(powerPoints, other);
    Assert.False(powerPoints.Equals(powerPoints.Value));
    Assert.False(powerPoints.Equals(null));
  }

  [Theory(DisplayName = "It should accept the inclusive power points bounds.")]
  [InlineData(PowerPoints.MinimumValue)]
  [InlineData(PowerPoints.MaximumValue)]
  public void Given_Boundary_When_ctor_Then_Created(byte value)
  {
    PowerPoints powerPoints = new(value);

    Assert.Equal(value, powerPoints.Value);
  }

  [Theory(DisplayName = "It should reject power points outside the inclusive bounds.")]
  [InlineData((byte)0)]
  [InlineData((byte)41)]
  [InlineData(byte.MaxValue)]
  public void Given_OutOfRange_When_ctor_Then_ValidationException(byte value)
  {
    ValidationException exception = Assert.Throws<ValidationException>(() => new PowerPoints(value));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "InclusiveBetweenValidator");
  }
}
