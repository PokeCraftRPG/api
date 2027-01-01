using FluentValidation;

namespace PokeGame.Core;

[Trait(Traits.Category, Categories.Unit)]
public class UrlTests
{
  [Fact(DisplayName = "It should trim an absolute HTTP URL and compare it.")]
  public void Given_PaddedHttpUrl_When_ctor_Then_Trimmed()
  {
    Url url = new("  https://example.com/ash.png  ");
    Url same = Url.TryCreate("https://example.com/ash.png")!;
    Url other = new("https://example.com/misty.png");

    Assert.Equal("https://example.com/ash.png", url.Value);
    Assert.Equal("https://example.com/ash.png", url.ToString());
    Assert.Equal(new Uri("https://example.com/ash.png"), url.Uri);
    Assert.Equal(url, same);
    Assert.Equal(url.GetHashCode(), same.GetHashCode());
    Assert.NotEqual(url, other);
    Assert.False(url.Equals(url.Value));
    Assert.False(url.Equals(null));
  }

  [Fact(DisplayName = "It should accept an HTTP URL constructed from a Uri.")]
  public void Given_HttpUri_When_ctor_Then_Stored()
  {
    Uri uri = new("https://example.com/ash.png");

    Url url = new(uri);

    Assert.Equal(uri, url.Uri);
    Assert.Equal(uri.ToString(), url.Value);
  }

  [Theory(DisplayName = "It should accept http and https schemes, including mixed casing.")]
  [InlineData("http://localhost/sprite.png")]
  [InlineData("https://example.com")]
  [InlineData("HTTPS://EXAMPLE.COM/Path")]
  public void Given_AllowedScheme_When_ctor_Then_Created(string value)
  {
    Url url = new(value);

    Assert.Equal(value, url.Value);
    Assert.True(url.Uri.IsAbsoluteUri);
  }

  [Fact(DisplayName = "It should accept a URL at the maximum length.")]
  public void Given_MaximumLength_When_ctor_Then_Created()
  {
    string prefix = "https://example.com/";
    string value = prefix + new string('a', Url.MaximumLength - prefix.Length);

    Url url = new(value);

    Assert.Equal(Url.MaximumLength, url.Value.Length);
    Assert.Equal(value, url.Value);
  }

  [Theory(DisplayName = "TryCreate: it should return null when the value is missing.")]
  [InlineData(null)]
  [InlineData("")]
  [InlineData("   ")]
  public void Given_Empty_When_TryCreate_Then_Null(string? value)
  {
    Assert.Null(Url.TryCreate(value));
  }

  [Fact(DisplayName = "TryCreate: it should create a URL from a valid absolute value.")]
  public void Given_ValidUrl_When_TryCreate_Then_Created()
  {
    Url? url = Url.TryCreate("  https://example.com/ash.png  ");

    Assert.NotNull(url);
    Assert.Equal("https://example.com/ash.png", url.Value);
  }

  [Theory(DisplayName = "It should reject an empty value.")]
  [InlineData("")]
  [InlineData("   ")]
  public void Given_Empty_When_ctor_Then_ValidationException(string value)
  {
    ValidationException exception = Assert.Throws<ValidationException>(() => new Url(value));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "NotEmptyValidator");
  }

  [Theory(DisplayName = "It should reject a value that is not an absolute HTTP(S) URL.")]
  [InlineData("/sprites/ash.png")]
  [InlineData("ftp://example.com/ash.png")]
  [InlineData("mailto:ash@example.com")]
  [InlineData("not-a-url")]
  public void Given_InvalidUrl_When_ctor_Then_ValidationException(string value)
  {
    ValidationException exception = Assert.Throws<ValidationException>(() => new Url(value));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "UrlValidator");
  }

  [Fact(DisplayName = "It should reject a relative Uri.")]
  public void Given_RelativeUri_When_ctor_Then_ValidationException()
  {
    Uri uri = new("/sprites/ash.png", UriKind.Relative);

    ValidationException exception = Assert.Throws<ValidationException>(() => new Url(uri));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "UrlValidator");
  }

  [Fact(DisplayName = "It should reject a Uri whose scheme is not allowed.")]
  public void Given_FtpUri_When_ctor_Then_ValidationException()
  {
    Uri uri = new("ftp://example.com/ash.png");

    ValidationException exception = Assert.Throws<ValidationException>(() => new Url(uri));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "UrlValidator");
  }

  [Fact(DisplayName = "It should reject a value longer than the maximum.")]
  public void Given_TooLong_When_ctor_Then_ValidationException()
  {
    string prefix = "https://example.com/";
    string value = prefix + new string('a', Url.MaximumLength - prefix.Length + 1);

    ValidationException exception = Assert.Throws<ValidationException>(() => new Url(value));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "MaximumLengthValidator");
  }
}
