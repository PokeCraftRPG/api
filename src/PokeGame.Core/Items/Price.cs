using FluentValidation;
using PokeGame.Core.Validation;

namespace PokeGame.Core.Items;

public sealed class Price
{
  public const int MinimumValue = 1;
  public const int MaximumValue = 999999;

  public int Value { get; }

  public Price(int value)
  {
    Value = value;
    new Validator().ValidateAndThrow(this);
  }

  public override bool Equals(object? obj) => obj is Price price && price.Value == Value;
  public override int GetHashCode() => Value.GetHashCode();
  public override string ToString() => Value.ToString();

  private sealed class Validator : AbstractValidator<Price>
  {
    public Validator()
    {
      RuleFor(x => x.Value).Price();
    }
  }
}
