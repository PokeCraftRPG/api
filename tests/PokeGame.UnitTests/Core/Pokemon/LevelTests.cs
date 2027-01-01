using FluentValidation;

namespace PokeGame.Core.Pokemon;

[Trait(Traits.Category, Categories.Unit)]
public class LevelTests
{
  [Fact(DisplayName = "It should default to the maximum level and compare values.")]
  public void Given_Defaults_When_ctor_Then_MaximumLevel()
  {
    Level level = new();
    Level same = new(Level.MaximumValue);
    Level other = new(5);

    Assert.Equal(Level.MaximumValue, level.Value);
    Assert.Equal("100", level.ToString());
    Assert.Equal(level, same);
    Assert.Equal(level.GetHashCode(), same.GetHashCode());
    Assert.NotEqual(level, other);
    Assert.False(level.Equals(level.Value));
    Assert.False(level.Equals(null));
  }

  [Theory(DisplayName = "It should accept the inclusive level bounds.")]
  [InlineData(Level.MinimumValue)]
  [InlineData(Level.MaximumValue)]
  public void Given_Boundary_When_ctor_Then_Created(byte value)
  {
    Level level = new(value);

    Assert.Equal(value, level.Value);
  }

  [Theory(DisplayName = "It should reject a level outside the inclusive bounds.")]
  [InlineData((byte)0)]
  [InlineData((byte)101)]
  [InlineData(byte.MaxValue)]
  public void Given_OutOfRange_When_ctor_Then_ValidationException(byte value)
  {
    ValidationException exception = Assert.Throws<ValidationException>(() => new Level(value));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "InclusiveBetweenValidator");
  }
}
