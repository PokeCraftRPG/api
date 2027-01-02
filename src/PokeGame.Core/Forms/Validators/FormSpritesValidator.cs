using FluentValidation;
using PokeGame.Core.Validation;

namespace PokeGame.Core.Forms.Validators;

internal sealed class FormSpritesValidator : AbstractValidator<IFormSprites>
{
  public FormSpritesValidator()
  {
    RuleFor(x => x.Default).Url();
    When(x => x.Shiny is not null, () => RuleFor(x => x.Shiny!).Url());
    When(x => x.Female is not null, () => RuleFor(x => x.Female!).Url());
    When(x => x.FemaleShiny is not null, () => RuleFor(x => x.FemaleShiny!).Url());

    // TODO(fpion): all four URLs must be different.
  }
}
