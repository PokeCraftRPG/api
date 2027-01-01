using FluentValidation;

namespace PokeGame.Core.Trainers;

[Trait(Traits.Category, Categories.Unit)]
public class MoneyTests
{
  [Fact(DisplayName = "It should default to zero and compare amounts.")]
  public void Given_ValidValue_When_ctor_Then_Stored()
  {
    Money money = new();
    Money same = new(0);
    Money other = new(1500);

    Assert.Equal(0, money.Value);
    Assert.Equal("0", money.ToString());
    Assert.Equal(money, same);
    Assert.Equal(money.GetHashCode(), same.GetHashCode());
    Assert.NotEqual(money, other);
    Assert.False(money.Equals(money.Value));
    Assert.False(money.Equals(null));
  }

  [Theory(DisplayName = "It should accept the inclusive money bounds.")]
  [InlineData(Money.MinimumValue)]
  [InlineData(Money.MaximumValue)]
  public void Given_Boundary_When_ctor_Then_Created(int value)
  {
    Money money = new(value);

    Assert.Equal(value, money.Value);
  }

  [Theory(DisplayName = "It should reject an amount outside the inclusive bounds.")]
  [InlineData(-1)]
  [InlineData(Money.MaximumValue + 1)]
  [InlineData(int.MaxValue)]
  [InlineData(int.MinValue)]
  public void Given_OutOfRange_When_ctor_Then_ValidationException(int value)
  {
    ValidationException exception = Assert.Throws<ValidationException>(() => new Money(value));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "InclusiveBetweenValidator");
  }
}
