using FluentValidation;

namespace PokeGame.Core.Forms;

[Trait(Traits.Category, Categories.Unit)]
public class FormSpritesTests
{
  [Fact(DisplayName = "It should store a default sprite and compare equal instances.")]
  public void Given_DefaultSprite_When_ctor_Then_Stored()
  {
    Url @default = new("https://example.com/pikachu.png");
    FormSprites sprites = new(@default);
    FormSprites same = new(new Url("https://example.com/pikachu.png"));
    FormSprites other = new(new Url("https://example.com/raichu.png"));

    Assert.Equal(@default, sprites.Default);
    Assert.Null(sprites.Shiny);
    Assert.Null(sprites.Female);
    Assert.Null(sprites.FemaleShiny);
    Assert.Equal(sprites, same);
    Assert.Equal(sprites.GetHashCode(), same.GetHashCode());
    Assert.NotEqual(sprites, other);
  }

  [Fact(DisplayName = "It should store distinct shiny, female and female shiny sprites.")]
  public void Given_AllSprites_When_ctor_Then_Stored()
  {
    Url @default = new("https://example.com/pikachu.png");
    Url shiny = new("https://example.com/pikachu-shiny.png");
    Url female = new("https://example.com/pikachu-f.png");
    Url femaleShiny = new("https://example.com/pikachu-f-shiny.png");

    FormSprites sprites = new(@default, shiny, female, femaleShiny);

    Assert.Equal(@default, sprites.Default);
    Assert.Equal(shiny, sprites.Shiny);
    Assert.Equal(female, sprites.Female);
    Assert.Equal(femaleShiny, sprites.FemaleShiny);
  }

  [Fact(DisplayName = "It should allow a female sprite without a female shiny sprite.")]
  public void Given_FemaleWithoutFemaleShiny_When_ctor_Then_Stored()
  {
    Url female = new("https://example.com/pikachu-f.png");

    FormSprites sprites = new(new Url("https://example.com/pikachu.png"), female: female);

    Assert.Equal(female, sprites.Female);
    Assert.Null(sprites.FemaleShiny);
  }

  [Theory(DisplayName = "It should reject duplicate sprite URLs.")]
  [InlineData("shiny")]
  [InlineData("female")]
  [InlineData("female-shiny")]
  public void Given_DuplicateSprites_When_ctor_Then_ValidationException(string duplicate)
  {
    Url @default = new("https://example.com/pikachu.png");
    Url other = new("https://example.com/pikachu-f.png");

    Action construct = duplicate switch
    {
      "shiny" => () => new FormSprites(@default, @default),
      "female" => () => new FormSprites(@default, female: @default),
      _ => () => new FormSprites(@default, female: other, femaleShiny: other)
    };

    ValidationException exception = Assert.Throws<ValidationException>(construct);

    Assert.Contains(exception.Errors, error => error.ErrorCode == "FormSpritesValidator");
  }

  [Fact(DisplayName = "It should reject a female shiny sprite when the female sprite is missing.")]
  public void Given_FemaleShinyWithoutFemale_When_ctor_Then_ValidationException()
  {
    ValidationException exception = Assert.Throws<ValidationException>(
      () => new FormSprites(
        new Url("https://example.com/pikachu.png"),
        femaleShiny: new Url("https://example.com/pikachu-f-shiny.png")));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "NullValidator");
  }
}
