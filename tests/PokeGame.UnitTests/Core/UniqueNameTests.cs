using FluentValidation;

namespace PokeGame.Core;

[Trait(Traits.Category, Categories.Unit)]
public class UniqueNameTests
{
  [Fact(DisplayName = "It should trim the value and expose it.")]
  public void Given_PaddedValue_When_ctor_Then_Trimmed()
  {
    UniqueName uniqueName = new("  kanto-region  ");

    Assert.Equal("kanto-region", uniqueName.Value);
    Assert.Equal("kanto-region", uniqueName.ToString());
  }

  [Fact(DisplayName = "It should compare the original casing.")]
  public void Given_DifferentCasing_When_Equals_Then_NotEqual()
  {
    UniqueName left = new("Kanto");
    UniqueName right = new("kanto");
    UniqueName same = new("  Kanto  ");

    Assert.Equal(left, same);
    Assert.Equal(left.GetHashCode(), same.GetHashCode());
    Assert.NotEqual(left, right);
    Assert.False(left.Equals(left.Value));
    Assert.False(left.Equals(null));
  }

  [Fact(DisplayName = "It should accept a slug that uses every allowed character, up to the maximum length.")]
  public void Given_AllowedCharacters_When_ctor_Then_Created()
  {
    string value = new string('a', UniqueName.MaximumLength);

    UniqueName uniqueName = new(value);

    Assert.Equal(value, uniqueName.Value);
  }

  [Theory(DisplayName = "It should reject a value that is not a slug.")]
  [InlineData("kanto region")]
  [InlineData("kanto_region")]
  [InlineData("-kanto")]
  [InlineData("kanto-")]
  [InlineData("kanto--region")]
  [InlineData("kanto!")]
  public void Given_InvalidSlug_When_ctor_Then_ValidationException(string value)
  {
    ValidationException exception = Assert.Throws<ValidationException>(() => new UniqueName(value));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "SlugValidator");
  }

  [Theory(DisplayName = "It should reject an empty value.")]
  [InlineData("")]
  [InlineData("   ")]
  public void Given_Empty_When_ctor_Then_ValidationException(string value)
  {
    ValidationException exception = Assert.Throws<ValidationException>(() => new UniqueName(value));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "NotEmptyValidator");
  }

  [Fact(DisplayName = "It should reject a value longer than the maximum.")]
  public void Given_TooLong_When_ctor_Then_ValidationException()
  {
    string value = new('a', UniqueName.MaximumLength + 1);

    ValidationException exception = Assert.Throws<ValidationException>(() => new UniqueName(value));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "MaximumLengthValidator");
  }

  [Theory(DisplayName = "TryCreate: it should return null when the value is missing.")]
  [InlineData(null)]
  [InlineData("")]
  [InlineData("   ")]
  public void Given_Empty_When_TryCreate_Then_Null(string? value)
  {
    Assert.Null(UniqueName.TryCreate(value));
  }

  [Fact(DisplayName = "TryCreate: it should create a unique name from a valid slug.")]
  public void Given_ValidSlug_When_TryCreate_Then_Created()
  {
    UniqueName? uniqueName = UniqueName.TryCreate("  johto  ");

    Assert.NotNull(uniqueName);
    Assert.Equal("johto", uniqueName.Value);
  }
}
