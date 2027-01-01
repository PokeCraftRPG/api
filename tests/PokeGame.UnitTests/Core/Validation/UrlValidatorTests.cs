using FluentValidation;

namespace PokeGame.Core.Validation;

[Trait(Traits.Category, Categories.Unit)]
public class UrlValidatorTests
{
  private readonly ValidationContext<UrlValidatorTests> _context;
  private readonly UrlValidator<UrlValidatorTests> _validator = new();

  public UrlValidatorTests()
  {
    _context = new ValidationContext<UrlValidatorTests>(this);
  }

  [Fact(DisplayName = "It should default to the http and https schemes.")]
  public void Given_Defaults_When_Constructed_Then_HttpSchemes()
  {
    Assert.Equal("UrlValidator", _validator.Name);
    Assert.Contains("http", _validator.Schemes);
    Assert.Contains("https", _validator.Schemes);
    Assert.Equal(2, _validator.Schemes.Count);
  }

  [Fact(DisplayName = "GetDefaultMessageTemplate: it should return the correct default message template.")]
  public void Given_Validator_When_GetDefaultMessageTemplate_Then_CorrectMessage()
  {
    Assert.Equal(
      "'{PropertyName}' must be a valid absolute Uniform Resource Locator (URL) using one of the following schemes: http, https.",
      _validator.GetDefaultMessageTemplate(errorCode: string.Empty));
  }

  [Theory(DisplayName = "IsValid: it should return false when the value is not an absolute HTTP(S) URL.")]
  [InlineData("")]
  [InlineData("    ")]
  [InlineData("/sprites/ash.png")]
  [InlineData("ftp://example.com/ash.png")]
  [InlineData("mailto:ash@example.com")]
  [InlineData("file:///tmp/ash.png")]
  [InlineData("not-a-url")]
  public void Given_Invalid_When_IsValid_Then_FalseReturned(string value)
  {
    Assert.False(_validator.IsValid(_context, value));
  }

  [Theory(DisplayName = "IsValid: it should return true when the value is an absolute HTTP(S) URL.")]
  [InlineData("http://localhost/sprite.png")]
  [InlineData("https://example.com")]
  [InlineData("HTTPS://EXAMPLE.COM/Path")]
  public void Given_HttpUrl_When_IsValid_Then_TrueReturned(string value)
  {
    Assert.True(_validator.IsValid(_context, value));
  }

  [Fact(DisplayName = "IsValid: it should honour custom schemes regardless of casing.")]
  public void Given_CustomSchemes_When_IsValid_Then_CustomSchemesApplied()
  {
    UrlValidator<UrlValidatorTests> validator = new(["FTP"]);

    Assert.Contains("ftp", validator.Schemes);
    Assert.True(validator.IsValid(_context, "ftp://example.com/ash.png"));
    Assert.False(validator.IsValid(_context, "https://example.com/ash.png"));
    Assert.Contains("ftp", validator.GetDefaultMessageTemplate(errorCode: string.Empty));
  }
}
