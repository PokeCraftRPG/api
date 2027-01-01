using FluentValidation;

namespace PokeGame.Core;

[Trait(Traits.Category, Categories.Unit)]
public class NameTests
{
  [Fact(DisplayName = "It should trim the value and compare it.")]
  public void Given_PaddedValue_When_ctor_Then_Trimmed()
  {
    Name name = new("  Pallet Town  ");
    Name same = Name.TryCreate("Pallet Town")!;
    Name other = new("Viridian City");

    Assert.Equal("Pallet Town", name.Value);
    Assert.Equal("Pallet Town", name.ToString());
    Assert.Equal(name, same);
    Assert.Equal(name.GetHashCode(), same.GetHashCode());
    Assert.NotEqual(name, other);
    Assert.False(name.Equals(name.Value));
    Assert.False(name.Equals(null));
  }

  [Fact(DisplayName = "It should accept a value at the maximum length.")]
  public void Given_MaximumLength_When_ctor_Then_Created()
  {
    string value = new('a', Name.MaximumLength);

    Name name = new(value);

    Assert.Equal(value, name.Value);
  }

  [Theory(DisplayName = "TryCreate: it should return null when the value is missing.")]
  [InlineData(null)]
  [InlineData("")]
  [InlineData("   ")]
  public void Given_Empty_When_TryCreate_Then_Null(string? value)
  {
    Assert.Null(Name.TryCreate(value));
  }

  [Theory(DisplayName = "It should reject an empty value.")]
  [InlineData("")]
  [InlineData("   ")]
  public void Given_Empty_When_ctor_Then_ValidationException(string value)
  {
    ValidationException exception = Assert.Throws<ValidationException>(() => new Name(value));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "NotEmptyValidator");
  }

  [Fact(DisplayName = "It should reject a value longer than the maximum.")]
  public void Given_TooLong_When_ctor_Then_ValidationException()
  {
    string value = new('a', Name.MaximumLength + 1);

    ValidationException exception = Assert.Throws<ValidationException>(() => new Name(value));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "MaximumLengthValidator");
  }
}
