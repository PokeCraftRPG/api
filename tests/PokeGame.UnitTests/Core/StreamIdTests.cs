namespace PokeGame.Core;

[Trait(Traits.Category, Categories.Unit)]
public class StreamIdTests
{
  [Fact(DisplayName = "It should trim a string value.")]
  public void Given_PaddedValue_When_ctor_Then_Trimmed()
  {
    StreamId streamId = new("  stream-1  ");

    Assert.Equal("stream-1", streamId.Value);
    Assert.Equal("stream-1", streamId.ToString());
  }

  [Fact(DisplayName = "It should encode a GUID as a Base64Url value.")]
  public void Given_Guid_When_ctor_Then_Base64Url()
  {
    Guid guid = Guid.NewGuid();

    StreamId streamId = new(guid);

    Assert.Equal(StringHelper.ToBase64Url(guid), streamId.Value);
    Assert.Equal(guid, StringHelper.Base64UrlToGuid(streamId.Value));
  }

  [Fact(DisplayName = "NewId: it should generate distinct identifiers.")]
  public void Given_NewId_When_CalledTwice_Then_Distinct()
  {
    StreamId first = StreamId.NewId();
    StreamId second = StreamId.NewId();

    Assert.NotEqual(first, second);
    Assert.False(string.IsNullOrWhiteSpace(first.Value));
  }

  [Fact(DisplayName = "Equals: it should compare the trimmed value.")]
  public void Given_SameValue_When_Equals_Then_Equal()
  {
    StreamId left = new("stream-1");
    StreamId right = new("  stream-1  ");
    StreamId other = new("stream-2");

    Assert.Equal(left, right);
    Assert.Equal(left.GetHashCode(), right.GetHashCode());
    Assert.NotEqual(left, other);
    Assert.False(left.Equals(left.Value));
    Assert.False(left.Equals(null));
  }

  [Theory(DisplayName = "It should reject a missing value.")]
  [InlineData(null)]
  [InlineData("")]
  [InlineData("   ")]
  public void Given_Empty_When_ctor_Then_ArgumentException(string? value)
  {
    Assert.ThrowsAny<ArgumentException>(() => new StreamId(value!));
  }

  [Fact(DisplayName = "It should expose the maximum length constant.")]
  public void Given_Type_When_MaximumLength_Then_ByteMaxValue()
  {
    Assert.Equal(byte.MaxValue, StreamId.MaximumLength);
  }
}
