using FluentValidation;

namespace PokeGame.Core.Species;

[Trait(Traits.Category, Categories.Unit)]
public class NumberTests
{
  [Fact(DisplayName = "It should store a valid Pokédex number and compare it.")]
  public void Given_ValidValue_When_ctor_Then_Stored()
  {
    Number number = new(25);
    Number same = new(25);
    Number other = new(26);

    Assert.Equal(25, number.Value);
    Assert.Equal("25", number.ToString());
    Assert.Equal(number, same);
    Assert.Equal(number.GetHashCode(), same.GetHashCode());
    Assert.NotEqual(number, other);
    Assert.False(number.Equals(number.Value));
    Assert.False(number.Equals(null));
  }

  [Theory(DisplayName = "It should accept the inclusive Pokédex number bounds.")]
  [InlineData(Number.MinimumValue)]
  [InlineData(Number.MaximumValue)]
  public void Given_Boundary_When_ctor_Then_Created(int value)
  {
    Number number = new(value);

    Assert.Equal(value, number.Value);
  }

  [Theory(DisplayName = "It should reject a Pokédex number outside the inclusive bounds.")]
  [InlineData(0)]
  [InlineData(-1)]
  [InlineData(Number.MaximumValue + 1)]
  [InlineData(int.MaxValue)]
  [InlineData(int.MinValue)]
  public void Given_OutOfRange_When_ctor_Then_ValidationException(int value)
  {
    ValidationException exception = Assert.Throws<ValidationException>(() => new Number(value));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "InclusiveBetweenValidator");
  }
}
