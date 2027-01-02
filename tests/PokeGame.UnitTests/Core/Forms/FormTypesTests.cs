using FluentValidation;

namespace PokeGame.Core.Forms;

[Trait(Traits.Category, Categories.Unit)]
public class FormTypesTests
{
  [Fact(DisplayName = "It should default to a Normal type and compare equal instances.")]
  public void Given_Defaults_When_ctor_Then_Normal()
  {
    FormTypes types = new();
    FormTypes same = new(PokemonType.Normal);
    FormTypes other = new(PokemonType.Electric);

    Assert.Equal(PokemonType.Normal, types.Primary);
    Assert.Null(types.Secondary);
    Assert.Equal(types, same);
    Assert.Equal(types.GetHashCode(), same.GetHashCode());
    Assert.NotEqual(types, other);
  }

  [Fact(DisplayName = "It should store two distinct types.")]
  public void Given_SecondaryType_When_ctor_Then_Stored()
  {
    FormTypes types = new(PokemonType.Electric, PokemonType.Steel);

    Assert.Equal(PokemonType.Electric, types.Primary);
    Assert.Equal(PokemonType.Steel, types.Secondary);
  }

  [Fact(DisplayName = "Create: it should copy a valid types contract.")]
  public void Given_Contract_When_Create_Then_Copied()
  {
    TestFormTypes source = new(PokemonType.Fire, PokemonType.Flying);

    FormTypes types = FormTypes.Create(source);

    Assert.Equal(PokemonType.Fire, types.Primary);
    Assert.Equal(PokemonType.Flying, types.Secondary);
  }

  [Theory(DisplayName = "It should accept every defined primary type.")]
  [InlineData(PokemonType.Normal)]
  [InlineData(PokemonType.Water)]
  public void Given_DefinedPrimary_When_ctor_Then_Created(PokemonType primary)
  {
    FormTypes types = new(primary);

    Assert.Equal(primary, types.Primary);
  }

  [Fact(DisplayName = "It should reject a secondary type equal to the primary type.")]
  public void Given_SameSecondaryType_When_ctor_Then_ValidationException()
  {
    ValidationException exception = Assert.Throws<ValidationException>(
      () => new FormTypes(PokemonType.Electric, PokemonType.Electric));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "NotEqualValidator");
  }

  [Theory(DisplayName = "It should reject an undefined type.")]
  [InlineData((PokemonType)(-1), null)]
  [InlineData((PokemonType)99, null)]
  [InlineData(PokemonType.Electric, (PokemonType)99)]
  public void Given_UndefinedType_When_ctor_Then_ValidationException(PokemonType primary, PokemonType? secondary)
  {
    ValidationException exception = Assert.Throws<ValidationException>(() => new FormTypes(primary, secondary));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "EnumValidator");
  }

  [Fact(DisplayName = "Create: it should reject an invalid types contract.")]
  public void Given_InvalidContract_When_Create_Then_ValidationException()
  {
    TestFormTypes source = new(PokemonType.Fire, PokemonType.Fire);

    ValidationException exception = Assert.Throws<ValidationException>(() => FormTypes.Create(source));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "NotEqualValidator");
  }

  private sealed class TestFormTypes(PokemonType primary, PokemonType? secondary) : IFormTypes
  {
    public PokemonType Primary { get; } = primary;
    public PokemonType? Secondary { get; } = secondary;
  }
}
