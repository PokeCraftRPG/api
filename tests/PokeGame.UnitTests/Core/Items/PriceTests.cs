using FluentValidation;

namespace PokeGame.Core.Items;

[Trait(Traits.Category, Categories.Unit)]
public class PriceTests
{
  [Fact(DisplayName = "It should store a valid price and compare it.")]
  public void Given_ValidValue_When_ctor_Then_Stored()
  {
    Price price = new(200);
    Price same = new(200);
    Price other = new(300);

    Assert.Equal(200, price.Value);
    Assert.Equal("200", price.ToString());
    Assert.Equal(price, same);
    Assert.Equal(price.GetHashCode(), same.GetHashCode());
    Assert.NotEqual(price, other);
    Assert.False(price.Equals(price.Value));
    Assert.False(price.Equals(null));
  }

  [Theory(DisplayName = "It should accept the inclusive price bounds.")]
  [InlineData(Price.MinimumValue)]
  [InlineData(Price.MaximumValue)]
  public void Given_Boundary_When_ctor_Then_Created(int value)
  {
    Price price = new(value);

    Assert.Equal(value, price.Value);
  }

  [Theory(DisplayName = "It should reject a price outside the inclusive bounds.")]
  [InlineData(0)]
  [InlineData(-1)]
  [InlineData(Price.MaximumValue + 1)]
  [InlineData(int.MaxValue)]
  [InlineData(int.MinValue)]
  public void Given_OutOfRange_When_ctor_Then_ValidationException(int value)
  {
    ValidationException exception = Assert.Throws<ValidationException>(() => new Price(value));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "InclusiveBetweenValidator");
  }
}
