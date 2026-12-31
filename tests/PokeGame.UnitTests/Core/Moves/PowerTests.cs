using FluentValidation;

namespace PokeGame.Core.Moves;

[Trait(Traits.Category, Categories.Unit)]
public class PowerTests
{
  [Fact(DisplayName = "It should store a valid power and compare it.")]
  public void Given_ValidValue_When_ctor_Then_Stored()
  {
    Power power = new(40);
    Power same = new(40);
    Power other = new(90);

    Assert.Equal((byte)40, power.Value);
    Assert.Equal("40", power.ToString());
    Assert.Equal(power, same);
    Assert.Equal(power.GetHashCode(), same.GetHashCode());
    Assert.NotEqual(power, other);
    Assert.False(power.Equals(power.Value));
    Assert.False(power.Equals(null));
  }

  [Theory(DisplayName = "It should accept the inclusive power bounds.")]
  [InlineData(Power.MinimumValue)]
  [InlineData(Power.MaximumValue)]
  public void Given_Boundary_When_ctor_Then_Created(byte value)
  {
    Power power = new(value);

    Assert.Equal(value, power.Value);
  }

  [Theory(DisplayName = "It should reject a power outside the inclusive bounds.")]
  [InlineData((byte)0)]
  [InlineData((byte)251)]
  [InlineData(byte.MaxValue)]
  public void Given_OutOfRange_When_ctor_Then_ValidationException(byte value)
  {
    ValidationException exception = Assert.Throws<ValidationException>(() => new Power(value));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "InclusiveBetweenValidator");
  }
}
