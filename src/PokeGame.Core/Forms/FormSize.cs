using FluentValidation;
using PokeGame.Core.Forms.Validators;

namespace PokeGame.Core.Forms;

public sealed record FormSize : IFormSize
{
  public int Height { get; }
  public int Weight { get; }

  public FormSize(int height, int weight)
  {
    Height = height;
    Weight = weight;
    new FormSizeValidator().ValidateAndThrow(this);
  }

  public static FormSize Create(IFormSize size) => new(size.Height, size.Weight);
}
