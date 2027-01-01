namespace PokeGame.Core.Species;

public interface ISpeciesEggs
{
  EggGroup PrimaryGroup { get; }
  EggGroup? SecondaryGroup { get; }
  byte Cycles { get; }
}
