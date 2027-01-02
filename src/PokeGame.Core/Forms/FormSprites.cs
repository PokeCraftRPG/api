using FluentValidation;

namespace PokeGame.Core.Forms;

public sealed record FormSprites
{
  public Url Default { get; }
  public Url? Shiny { get; }
  public Url? Female { get; }
  public Url? FemaleShiny { get; }

  public FormSprites(Url @default, Url? shiny = null, Url? female = null, Url? femaleShiny = null)
  {
    Default = @default;
    Shiny = shiny;
    Female = female;
    FemaleShiny = femaleShiny;
    new Validator().ValidateAndThrow(this);
  }

  private sealed class Validator : AbstractValidator<FormSprites>
  {
    public Validator()
    {
      RuleFor(x => x).Must(HaveDistinctSprites)
        .WithErrorCode("FormSpritesValidator")
        .WithMessage("All sprite URLs must be distinct.");
      When(x => x.Female is null, () => RuleFor(x => x.FemaleShiny).Null());
    }

    private static bool HaveDistinctSprites(FormSprites sprites)
    {
      HashSet<Url> urls = [with(capacity: 4), sprites.Default];
      if (sprites.Shiny is not null && !urls.Add(sprites.Shiny))
      {
        return false;
      }
      if (sprites.Female is not null && !urls.Add(sprites.Female))
      {
        return false;
      }
      if (sprites.FemaleShiny is not null && !urls.Add(sprites.FemaleShiny))
      {
        return false;
      }
      return true;
    }
  }
}
