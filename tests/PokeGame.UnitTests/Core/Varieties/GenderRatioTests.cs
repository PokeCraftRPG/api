using FluentValidation;

namespace PokeGame.Core.Varieties;

[Trait(Traits.Category, Categories.Unit)]
public class GenderRatioTests
{
  [Fact(DisplayName = "It should store a valid gender ratio and compare it.")]
  public void Given_ValidValue_When_ctor_Then_Stored()
  {
    GenderRatio genderRatio = new(4);
    GenderRatio same = new(4);
    GenderRatio other = new(GenderRatio.AllMale);

    Assert.Equal((byte)4, genderRatio.Value);
    Assert.Equal("4", genderRatio.ToString());
    Assert.Equal(genderRatio, same);
    Assert.Equal(genderRatio.GetHashCode(), same.GetHashCode());
    Assert.NotEqual(genderRatio, other);
    Assert.False(genderRatio.Equals(genderRatio.Value));
    Assert.False(genderRatio.Equals(null));
  }

  [Theory(DisplayName = "It should accept the inclusive gender ratio bounds.")]
  [InlineData(GenderRatio.AllMale)]
  [InlineData(GenderRatio.AllFemale)]
  public void Given_Boundary_When_ctor_Then_Created(byte value)
  {
    GenderRatio genderRatio = new(value);

    Assert.Equal(value, genderRatio.Value);
  }

  [Theory(DisplayName = "It should reject a gender ratio outside the inclusive bounds.")]
  [InlineData((byte)9)]
  [InlineData(byte.MaxValue)]
  public void Given_OutOfRange_When_ctor_Then_ValidationException(byte value)
  {
    ValidationException exception = Assert.Throws<ValidationException>(() => new GenderRatio(value));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "InclusiveBetweenValidator");
  }
}
