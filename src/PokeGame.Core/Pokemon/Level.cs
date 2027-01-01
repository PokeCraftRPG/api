using FluentValidation;
using PokeGame.Core.Validation;

namespace PokeGame.Core.Pokemon;

public sealed class Level
{
  public const byte MinimumValue = 1;
  public const byte MaximumValue = 100;

  public byte Value { get; }

  public Level(byte value = MaximumValue)
  {
    Value = value;
    new Validator().ValidateAndThrow(this);
  }

  public override bool Equals(object? obj) => obj is Level level && level.Value == Value;
  public override int GetHashCode() => Value.GetHashCode();
  public override string ToString() => Value.ToString();

  private sealed class Validator : AbstractValidator<Level>
  {
    public Validator()
    {
      RuleFor(x => x.Value).Level();
    }
  }
}
