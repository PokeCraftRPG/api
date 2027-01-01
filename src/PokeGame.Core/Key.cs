using FluentValidation;
using PokeGame.Core.Validation;

namespace PokeGame.Core;

public sealed class Key
{
  public const int MaximumLength = byte.MaxValue;

  public string Value { get; }

  public Key(string value)
  {
    Value = value.Trim();
    new Validator().ValidateAndThrow(this);
  }

  public static Key? TryCreate(string? value) => string.IsNullOrWhiteSpace(value) ? null : new(value);

  public override bool Equals(object? obj) => obj is Key key && key.Value == Value;
  public override int GetHashCode() => Value.GetHashCode();
  public override string ToString() => Value;

  private sealed class Validator : AbstractValidator<Key>
  {
    public Validator()
    {
      RuleFor(x => x.Value).Key();
    }
  }
}
