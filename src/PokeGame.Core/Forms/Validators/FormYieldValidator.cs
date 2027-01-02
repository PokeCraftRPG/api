using FluentValidation;

namespace PokeGame.Core.Forms.Validators;

internal sealed class FormYieldValidator : AbstractValidator<IFormYield>
{
  private const byte MinimumStatisticYield = 0;
  private const byte MaximumStatisticYield = 3;
  private const int MinimumTotalYield = 1;
  private const int MaximumTotalYield = 4;

  public FormYieldValidator()
  {
    RuleFor(x => x.Experience).InclusiveBetween(1, 999);

    RuleFor(x => x.HP).InclusiveBetween(MinimumStatisticYield, MaximumStatisticYield);
    RuleFor(x => x.Attack).InclusiveBetween(MinimumStatisticYield, MaximumStatisticYield);
    RuleFor(x => x.Defense).InclusiveBetween(MinimumStatisticYield, MaximumStatisticYield);
    RuleFor(x => x.SpecialAttack).InclusiveBetween(MinimumStatisticYield, MaximumStatisticYield);
    RuleFor(x => x.SpecialDefense).InclusiveBetween(MinimumStatisticYield, MaximumStatisticYield);
    RuleFor(x => x.Speed).InclusiveBetween(MinimumStatisticYield, MaximumStatisticYield);

    RuleFor(x => x).Must(HaveAValidTotal)
      .WithErrorCode(nameof(FormYieldValidator))
      .WithMessage($"The total Effort Value yield must be comprised between {MinimumTotalYield} and {MaximumTotalYield}.");
  }

  private static bool HaveAValidTotal(IFormYield yield)
  {
    int total = yield.HP + yield.Attack + yield.Defense + yield.SpecialAttack + yield.SpecialDefense + yield.Speed;
    return total >= MinimumTotalYield && total <= MaximumTotalYield;
  }
}
