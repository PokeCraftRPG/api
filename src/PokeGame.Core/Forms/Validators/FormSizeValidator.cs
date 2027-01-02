using FluentValidation;

namespace PokeGame.Core.Forms.Validators;

internal sealed class FormSizeValidator : AbstractValidator<IFormSize>
{
  public FormSizeValidator()
  {
    RuleFor(x => x.Height).InclusiveBetween(1, 9999);
    RuleFor(x => x.Weight).InclusiveBetween(1, 9999);
  }
}
