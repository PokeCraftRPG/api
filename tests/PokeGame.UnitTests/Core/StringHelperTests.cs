namespace PokeGame.Core;

[Trait(Traits.Category, Categories.Unit)]
public class StringHelperTests
{
  [Fact(DisplayName = "It should round-trip a GUID through Base64Url.")]
  public void Given_Guid_When_ToBase64Url_Then_RoundTrips()
  {
    Guid guid = Guid.NewGuid();

    string encoded = StringHelper.ToBase64Url(guid);

    Assert.Equal(guid, StringHelper.Base64UrlToGuid(encoded));
    Assert.DoesNotContain('+', encoded);
    Assert.DoesNotContain('/', encoded);
    Assert.DoesNotContain('=', encoded);
  }

  [Fact(DisplayName = "It should convert Base64Url back to standard Base64.")]
  public void Given_Base64Url_When_Base64UrlToBase64_Then_StandardBase64()
  {
    byte[] bytes = Guid.NewGuid().ToByteArray();
    string base64 = Convert.ToBase64String(bytes);
    string base64Url = StringHelper.ToBase64Url(base64);

    Assert.Equal(base64, StringHelper.Base64UrlToBase64(base64Url));
    Assert.Equal(bytes, StringHelper.Base64UrlToBytes(base64Url));
  }

  [Fact(DisplayName = "It should encode raw bytes as Base64Url.")]
  public void Given_Bytes_When_ToBase64Url_Then_Encoded()
  {
    byte[] bytes = [0xFB, 0xFF, 0xEF];

    string encoded = StringHelper.ToBase64Url(bytes);

    Assert.Equal(bytes, StringHelper.Base64UrlToBytes(encoded));
    Assert.DoesNotContain('+', encoded);
    Assert.DoesNotContain('/', encoded);
  }

  [Fact(DisplayName = "It should reject an invalid Base64Url value.")]
  public void Given_InvalidValue_When_Base64UrlToBytes_Then_Throws()
  {
    Assert.ThrowsAny<Exception>(() => StringHelper.Base64UrlToBytes("%%%"));
  }
}
