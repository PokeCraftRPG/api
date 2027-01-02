using FluentValidation;

namespace PokeGame.Core.Forms;

[Trait(Traits.Category, Categories.Unit)]
public class FormSizeTests
{
  [Fact(DisplayName = "It should store height and weight and compare equal instances.")]
  public void Given_ValidSize_When_ctor_Then_Stored()
  {
    FormSize size = new(4, 60);
    FormSize same = new(4, 60);
    FormSize other = new(8, 300);

    Assert.Equal(4, size.Height);
    Assert.Equal(60, size.Weight);
    Assert.Equal(size, same);
    Assert.Equal(size.GetHashCode(), same.GetHashCode());
    Assert.NotEqual(size, other);
  }

  [Fact(DisplayName = "Create: it should copy a valid size contract.")]
  public void Given_Contract_When_Create_Then_Copied()
  {
    TestFormSize source = new(4, 60);

    FormSize size = FormSize.Create(source);

    Assert.Equal(4, size.Height);
    Assert.Equal(60, size.Weight);
  }

  [Theory(DisplayName = "It should accept the inclusive height and weight bounds.")]
  [InlineData(1, 1)]
  [InlineData(9999, 9999)]
  public void Given_BoundarySize_When_ctor_Then_Created(int height, int weight)
  {
    FormSize size = new(height, weight);

    Assert.Equal(height, size.Height);
    Assert.Equal(weight, size.Weight);
  }

  [Theory(DisplayName = "It should reject a height or weight outside the inclusive bounds.")]
  [InlineData(0, 1)]
  [InlineData(1, 0)]
  [InlineData(-1, 1)]
  [InlineData(1, -1)]
  [InlineData(10000, 1)]
  [InlineData(1, 10000)]
  public void Given_OutOfRangeSize_When_ctor_Then_ValidationException(int height, int weight)
  {
    ValidationException exception = Assert.Throws<ValidationException>(() => new FormSize(height, weight));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "InclusiveBetweenValidator");
  }

  [Fact(DisplayName = "Create: it should reject an invalid size contract.")]
  public void Given_InvalidContract_When_Create_Then_ValidationException()
  {
    TestFormSize source = new(0, 60);

    ValidationException exception = Assert.Throws<ValidationException>(() => FormSize.Create(source));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "InclusiveBetweenValidator");
  }

  private sealed class TestFormSize(int height, int weight) : IFormSize
  {
    public int Height { get; } = height;
    public int Weight { get; } = weight;
  }
}
