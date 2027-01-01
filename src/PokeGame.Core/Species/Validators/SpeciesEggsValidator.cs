using FluentValidation;

namespace PokeGame.Core.Species.Validators;

internal sealed class SpeciesEggsValidator : AbstractValidator<ISpeciesEggs>
{
  public SpeciesEggsValidator()
  {
    RuleFor(x => x.PrimaryGroup).IsInEnum();
    When(x => x.PrimaryGroup == EggGroup.NoEggsDiscovered || x.PrimaryGroup == EggGroup.Ditto, () => RuleFor(x => x.SecondaryGroup).Null())
      .Otherwise(() => RuleFor(x => x.SecondaryGroup).IsInEnum().NotEqual(EggGroup.NoEggsDiscovered).NotEqual(EggGroup.Ditto).NotEqual(x => x.PrimaryGroup));
    RuleFor(x => x.Cycles).InclusiveBetween(SpeciesEggs.MinimumCycles, SpeciesEggs.MaximumCycles);
  }
}
