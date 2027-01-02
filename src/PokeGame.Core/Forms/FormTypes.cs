using FluentValidation;
using PokeGame.Core.Forms.Validators;

namespace PokeGame.Core.Forms;

public sealed record FormTypes : IFormTypes
{
  public PokemonType Primary { get; }
  public PokemonType? Secondary { get; }

  public FormTypes(PokemonType primary = PokemonType.Normal, PokemonType? secondary = null)
  {
    Primary = primary;
    Secondary = secondary;
    new FormTypesValidator().ValidateAndThrow(this);
  }

  public static FormTypes Create(IFormTypes types) => new(types.Primary, types.Secondary);
}
