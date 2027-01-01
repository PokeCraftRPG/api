using FluentValidation;

namespace PokeGame.Core.Species;

[Trait(Traits.Category, Categories.Unit)]
public class CatchRateTests
{
  [Fact(DisplayName = "It should default to the maximum catch rate and compare values.")]
  public void Given_ValidValue_When_ctor_Then_Stored()
  {
    CatchRate catchRate = new();
    CatchRate same = new(CatchRate.MaximumValue);
    CatchRate other = new(45);

    Assert.Equal(CatchRate.MaximumValue, catchRate.Value);
    Assert.Equal("255", catchRate.ToString());
    Assert.Equal(catchRate, same);
    Assert.Equal(catchRate.GetHashCode(), same.GetHashCode());
    Assert.NotEqual(catchRate, other);
    Assert.False(catchRate.Equals(catchRate.Value));
    Assert.False(catchRate.Equals(null));
  }

  [Theory(DisplayName = "It should accept the inclusive catch rate bounds.")]
  [InlineData(CatchRate.MinimumValue)]
  [InlineData(CatchRate.MaximumValue)]
  public void Given_Boundary_When_ctor_Then_Created(byte value)
  {
    CatchRate catchRate = new(value);

    Assert.Equal(value, catchRate.Value);
  }

  [Fact(DisplayName = "It should reject a catch rate below the minimum.")]
  public void Given_Zero_When_ctor_Then_ValidationException()
  {
    ValidationException exception = Assert.Throws<ValidationException>(() => new CatchRate(0));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "GreaterThanOrEqualValidator");
  }
}
