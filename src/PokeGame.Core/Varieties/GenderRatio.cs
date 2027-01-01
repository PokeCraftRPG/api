using FluentValidation;
using PokeGame.Core.Validation;

namespace PokeGame.Core.Varieties;

public sealed class GenderRatio
{
  public const byte AllMale = 0;
  public const byte AllFemale = 8;

  public byte Value { get; }

  public GenderRatio(byte value)
  {
    Value = value;
    new Validator().ValidateAndThrow(this);
  }

  public override bool Equals(object? obj) => obj is GenderRatio genderRatio && genderRatio.Value == Value;
  public override int GetHashCode() => Value.GetHashCode();
  public override string ToString() => Value.ToString();

  private sealed class Validator : AbstractValidator<GenderRatio>
  {
    public Validator()
    {
      RuleFor(x => x.Value).GenderRatio();
    }
  }
}
