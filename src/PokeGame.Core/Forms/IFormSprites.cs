namespace PokeGame.Core.Forms;

public interface IFormSprites
{
  string Default { get; }
  string? Shiny { get; }
  string? Female { get; }
  string? FemaleShiny { get; }
}
