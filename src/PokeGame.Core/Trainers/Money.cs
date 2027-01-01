using FluentValidation;
using PokeGame.Core.Validation;

namespace PokeGame.Core.Trainers;

public sealed class Money
{
  public const int MinimumValue = 0;
  public const int MaximumValue = 9999999;

  public int Value { get; }

  public Money(int value = 0)
  {
    Value = value;
    new Validator().ValidateAndThrow(this);
  }

  public override bool Equals(object? obj) => obj is Money money && money.Value == Value;
  public override int GetHashCode() => Value.GetHashCode();
  public override string ToString() => Value.ToString();

  private sealed class Validator : AbstractValidator<Money>
  {
    public Validator()
    {
      RuleFor(x => x.Value).Money();
    }
  }
}
