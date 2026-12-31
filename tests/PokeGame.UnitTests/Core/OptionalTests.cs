namespace PokeGame.Core;

[Trait(Traits.Category, Categories.Unit)]
public class OptionalTests
{
  [Fact(DisplayName = "It should wrap a present value.")]
  public void Given_Value_When_ctor_Then_Wrapped()
  {
    Optional<string> optional = new("kanto");

    Assert.Equal("kanto", optional.Value);
  }

  [Fact(DisplayName = "It should wrap a null value as an explicit empty optional.")]
  public void Given_Null_When_ctor_Then_ValueNull()
  {
    Optional<string> optional = new(null);

    Assert.Null(optional.Value);
  }

  [Fact(DisplayName = "Equals: it should compare the wrapped value.")]
  public void Given_Optionals_When_Equals_Then_ValueCompared()
  {
    Optional<string> left = new("kanto");
    Optional<string> same = new("kanto");
    Optional<string> other = new("johto");
    Optional<string> empty = new(null);

    Assert.Equal(left, same);
    Assert.Equal(left.GetHashCode(), same.GetHashCode());
    Assert.NotEqual(left, other);
    Assert.NotEqual(left, empty);
  }
}
