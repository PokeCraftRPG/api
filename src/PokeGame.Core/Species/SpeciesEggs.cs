using FluentValidation;
using PokeGame.Core.Species.Validators;

namespace PokeGame.Core.Species;

public sealed record SpeciesEggs : ISpeciesEggs
{
  public const byte MinimumCycles = 1;
  public const byte MaximumCycles = 120;

  public EggGroup PrimaryGroup { get; }
  public EggGroup? SecondaryGroup { get; }
  public byte Cycles { get; }

  public SpeciesEggs(EggGroup primaryGroup = EggGroup.NoEggsDiscovered, EggGroup? secondaryGroup = null, byte cycles = MaximumCycles)
  {
    PrimaryGroup = primaryGroup;
    SecondaryGroup = secondaryGroup;
    Cycles = cycles;
    new SpeciesEggsValidator().ValidateAndThrow(this);
  }

  public static SpeciesEggs Create(ISpeciesEggs eggs) => new(eggs.PrimaryGroup, eggs.SecondaryGroup, eggs.Cycles);
}
