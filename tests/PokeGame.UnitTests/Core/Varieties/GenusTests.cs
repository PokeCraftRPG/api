using FluentValidation;

namespace PokeGame.Core.Varieties;

[Trait(Traits.Category, Categories.Unit)]
public class GenusTests
{
  [Fact(DisplayName = "It should trim the value and compare it.")]
  public void Given_PaddedValue_When_ctor_Then_Trimmed()
  {
    Genus genus = new("  Mouse  ");
    Genus same = Genus.TryCreate("Mouse")!;
    Genus other = new("Seed");

    Assert.Equal("Mouse", genus.Value);
    Assert.Equal("Mouse", genus.ToString());
    Assert.Equal(genus, same);
    Assert.Equal(genus.GetHashCode(), same.GetHashCode());
    Assert.NotEqual(genus, other);
    Assert.False(genus.Equals(genus.Value));
    Assert.False(genus.Equals(null));
  }

  [Fact(DisplayName = "It should accept a value at the maximum length.")]
  public void Given_MaximumLength_When_ctor_Then_Created()
  {
    string value = new('a', Genus.MaximumLength);

    Genus genus = new(value);

    Assert.Equal(value, genus.Value);
  }

  [Theory(DisplayName = "TryCreate: it should return null when the value is missing.")]
  [InlineData(null)]
  [InlineData("")]
  [InlineData("   ")]
  public void Given_Empty_When_TryCreate_Then_Null(string? value)
  {
    Assert.Null(Genus.TryCreate(value));
  }

  [Fact(DisplayName = "TryCreate: it should create a genus from a valid value.")]
  public void Given_ValidValue_When_TryCreate_Then_Created()
  {
    Genus? genus = Genus.TryCreate("  Lizard  ");

    Assert.NotNull(genus);
    Assert.Equal("Lizard", genus.Value);
  }

  [Theory(DisplayName = "It should reject an empty value.")]
  [InlineData("")]
  [InlineData("   ")]
  public void Given_Empty_When_ctor_Then_ValidationException(string value)
  {
    ValidationException exception = Assert.Throws<ValidationException>(() => new Genus(value));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "NotEmptyValidator");
  }

  [Fact(DisplayName = "It should reject a value longer than the maximum.")]
  public void Given_TooLong_When_ctor_Then_ValidationException()
  {
    string value = new('a', Genus.MaximumLength + 1);

    ValidationException exception = Assert.Throws<ValidationException>(() => new Genus(value));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "MaximumLengthValidator");
  }
}
