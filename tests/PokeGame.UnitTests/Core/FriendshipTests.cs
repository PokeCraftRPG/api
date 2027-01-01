namespace PokeGame.Core;

[Trait(Traits.Category, Categories.Unit)]
public class FriendshipTests
{
  [Fact(DisplayName = "It should default to zero and compare values.")]
  public void Given_ValidValue_When_ctor_Then_Stored()
  {
    Friendship friendship = new();
    Friendship same = new(0);
    Friendship other = new(70);

    Assert.Equal((byte)0, friendship.Value);
    Assert.Equal("0", friendship.ToString());
    Assert.Equal(friendship, same);
    Assert.Equal(friendship.GetHashCode(), same.GetHashCode());
    Assert.NotEqual(friendship, other);
    Assert.False(friendship.Equals(friendship.Value));
    Assert.False(friendship.Equals(null));
  }

  [Theory(DisplayName = "It should accept the full byte friendship range.")]
  [InlineData((byte)0)]
  [InlineData((byte)70)]
  [InlineData(byte.MaxValue)]
  public void Given_Boundary_When_ctor_Then_Created(byte value)
  {
    Friendship friendship = new(value);

    Assert.Equal(value, friendship.Value);
  }
}
