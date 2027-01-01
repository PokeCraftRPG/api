using FluentValidation;

namespace PokeGame.Core.Trainers;

[Trait(Traits.Category, Categories.Unit)]
public class LicenseTests
{
  [Fact(DisplayName = "It should trim, uppercase and compare the license.")]
  public void Given_PaddedValue_When_ctor_Then_Formatted()
  {
    License license = new("  ash-001  ");
    License same = License.TryCreate("ASH-001")!;
    License other = new("misty-002");

    Assert.Equal("ASH-001", license.Value);
    Assert.Equal("ASH-001", license.ToString());
    Assert.Equal("ASH-001", License.Format("  ash-001  "));
    Assert.Equal(license, same);
    Assert.Equal(license.GetHashCode(), same.GetHashCode());
    Assert.NotEqual(license, other);
    Assert.False(license.Equals(license.Value));
    Assert.False(license.Equals(null));
  }

  [Fact(DisplayName = "It should accept a value at the maximum length.")]
  public void Given_MaximumLength_When_ctor_Then_Created()
  {
    string value = new('a', License.MaximumLength);

    License license = new(value);

    Assert.Equal(new string('A', License.MaximumLength), license.Value);
  }

  [Theory(DisplayName = "TryCreate: it should return null when the value is missing.")]
  [InlineData(null)]
  [InlineData("")]
  [InlineData("   ")]
  public void Given_Empty_When_TryCreate_Then_Null(string? value)
  {
    Assert.Null(License.TryCreate(value));
  }

  [Fact(DisplayName = "TryCreate: it should create a license from a valid value.")]
  public void Given_ValidValue_When_TryCreate_Then_Created()
  {
    License? license = License.TryCreate("  misty-002  ");

    Assert.NotNull(license);
    Assert.Equal("MISTY-002", license.Value);
  }

  [Theory(DisplayName = "It should reject an empty value.")]
  [InlineData("")]
  [InlineData("   ")]
  public void Given_Empty_When_ctor_Then_ValidationException(string value)
  {
    ValidationException exception = Assert.Throws<ValidationException>(() => new License(value));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "NotEmptyValidator");
  }

  [Fact(DisplayName = "It should reject a value longer than the maximum.")]
  public void Given_TooLong_When_ctor_Then_ValidationException()
  {
    string value = new('a', License.MaximumLength + 1);

    ValidationException exception = Assert.Throws<ValidationException>(() => new License(value));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "MaximumLengthValidator");
  }
}
