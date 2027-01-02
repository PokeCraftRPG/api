using FluentValidation;
using PokeGame.Core.Forms.Validators;

namespace PokeGame.Core.Forms;

public sealed record FormYield : IFormYield
{
  public int Experience { get; }

  public byte HP { get; }
  public byte Attack { get; }
  public byte Defense { get; }
  public byte SpecialAttack { get; }
  public byte SpecialDefense { get; }
  public byte Speed { get; }

  public FormYield(int experience, byte hp, byte attack, byte defense, byte specialAttack, byte specialDefense, byte speed)
  {
    Experience = experience;

    HP = hp;
    Attack = attack;
    Defense = defense;
    SpecialAttack = specialAttack;
    SpecialDefense = specialDefense;
    Speed = speed;

    new FormYieldValidator().ValidateAndThrow(this);
  }

  public static FormYield Create(IFormYield yield) => new(yield.Experience, yield.HP, yield.Attack, yield.Defense, yield.SpecialAttack, yield.SpecialDefense, yield.Speed);
}
