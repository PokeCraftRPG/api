using FluentValidation;
using Logitar;
using PokeGame.Core.Forms.Validators;

namespace PokeGame.Core.Forms;

public sealed record FormSprites : IFormSprites // TODO(fpion): string vs URL?
{
  public string Default { get; }
  public string? Shiny { get; }
  public string? Female { get; }
  public string? FemaleShiny { get; }

  public FormSprites(string @default, string? shiny = null, string? female = null, string? femaleShiny = null)
  {
    Default = @default.Trim();
    Shiny = shiny?.CleanTrim();
    Female = female?.CleanTrim();
    FemaleShiny = femaleShiny?.CleanTrim();
    new FormSpritesValidator().ValidateAndThrow(this);
  }
}
