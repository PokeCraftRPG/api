using FluentValidation;
using PokeGame.Core.Validation;

namespace PokeGame.Core.Species;

public sealed class CatchRate
{
  public const byte MinimumValue = 1;
  public const byte MaximumValue = byte.MaxValue;

  public byte Value { get; }

  public CatchRate(byte value = MaximumValue)
  {
    Value = value;
    new Validator().ValidateAndThrow(this);
  }

  public override bool Equals(object? obj) => obj is CatchRate catchRate && catchRate.Value == Value;
  public override int GetHashCode() => Value.GetHashCode();
  public override string ToString() => Value.ToString();

  private sealed class Validator : AbstractValidator<CatchRate>
  {
    public Validator()
    {
      RuleFor(x => x.Value).CatchRate();
    }
  }
}
