using FluentValidation;

namespace PokeGame.Core.Forms;

[Trait(Traits.Category, Categories.Unit)]
public class FormYieldTests
{
  [Fact(DisplayName = "It should store experience and effort values and compare equal instances.")]
  public void Given_ValidYield_When_ctor_Then_Stored()
  {
    FormYield yield = new(112, 0, 0, 0, 0, 0, 2);
    FormYield same = new(112, 0, 0, 0, 0, 0, 2);
    FormYield other = new(243, 0, 0, 0, 0, 0, 3);

    Assert.Equal(112, yield.Experience);
    Assert.Equal((byte)0, yield.HP);
    Assert.Equal((byte)0, yield.Attack);
    Assert.Equal((byte)0, yield.Defense);
    Assert.Equal((byte)0, yield.SpecialAttack);
    Assert.Equal((byte)0, yield.SpecialDefense);
    Assert.Equal((byte)2, yield.Speed);
    Assert.Equal(yield, same);
    Assert.Equal(yield.GetHashCode(), same.GetHashCode());
    Assert.NotEqual(yield, other);
  }

  [Fact(DisplayName = "Create: it should copy a valid yield contract.")]
  public void Given_Contract_When_Create_Then_Copied()
  {
    TestFormYield source = new(112, 0, 0, 0, 0, 0, 2);

    FormYield yield = FormYield.Create(source);

    Assert.Equal(112, yield.Experience);
    Assert.Equal((byte)2, yield.Speed);
  }

  [Theory(DisplayName = "It should accept the inclusive experience bounds.")]
  [InlineData(1)]
  [InlineData(999)]
  public void Given_BoundaryExperience_When_ctor_Then_Created(int experience)
  {
    FormYield yield = new(experience, 1, 0, 0, 0, 0, 0);

    Assert.Equal(experience, yield.Experience);
  }

  [Theory(DisplayName = "It should accept effort totals at the inclusive bounds, including a maximum single yield.")]
  [InlineData((byte)1, (byte)0, (byte)0, (byte)0, (byte)0, (byte)0)]
  [InlineData((byte)3, (byte)1, (byte)0, (byte)0, (byte)0, (byte)0)]
  [InlineData((byte)0, (byte)0, (byte)0, (byte)0, (byte)0, (byte)3)]
  public void Given_BoundaryEffort_When_ctor_Then_Created(
    byte hp,
    byte attack,
    byte defense,
    byte specialAttack,
    byte specialDefense,
    byte speed)
  {
    FormYield yield = new(64, hp, attack, defense, specialAttack, specialDefense, speed);

    Assert.Equal(hp, yield.HP);
    Assert.Equal(attack, yield.Attack);
    Assert.Equal(defense, yield.Defense);
    Assert.Equal(specialAttack, yield.SpecialAttack);
    Assert.Equal(specialDefense, yield.SpecialDefense);
    Assert.Equal(speed, yield.Speed);
  }

  [Theory(DisplayName = "It should reject experience outside the inclusive bounds.")]
  [InlineData(0)]
  [InlineData(1000)]
  [InlineData(-1)]
  public void Given_OutOfRangeExperience_When_ctor_Then_ValidationException(int experience)
  {
    ValidationException exception = Assert.Throws<ValidationException>(
      () => new FormYield(experience, 1, 0, 0, 0, 0, 0));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "InclusiveBetweenValidator");
  }

  [Theory(DisplayName = "It should reject a statistic yield above the maximum.")]
  [InlineData((byte)4, (byte)0, (byte)0, (byte)0, (byte)0, (byte)0)]
  [InlineData((byte)0, (byte)4, (byte)0, (byte)0, (byte)0, (byte)0)]
  [InlineData((byte)0, (byte)0, (byte)4, (byte)0, (byte)0, (byte)0)]
  [InlineData((byte)0, (byte)0, (byte)0, (byte)4, (byte)0, (byte)0)]
  [InlineData((byte)0, (byte)0, (byte)0, (byte)0, (byte)4, (byte)0)]
  [InlineData((byte)0, (byte)0, (byte)0, (byte)0, (byte)0, (byte)4)]
  public void Given_OutOfRangeStatisticYield_When_ctor_Then_ValidationException(
    byte hp,
    byte attack,
    byte defense,
    byte specialAttack,
    byte specialDefense,
    byte speed)
  {
    ValidationException exception = Assert.Throws<ValidationException>(
      () => new FormYield(64, hp, attack, defense, specialAttack, specialDefense, speed));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "InclusiveBetweenValidator");
  }

  [Theory(DisplayName = "It should reject an effort total outside the inclusive bounds.")]
  [InlineData((byte)0, (byte)0, (byte)0, (byte)0, (byte)0, (byte)0)]
  [InlineData((byte)3, (byte)2, (byte)0, (byte)0, (byte)0, (byte)0)]
  [InlineData((byte)1, (byte)1, (byte)1, (byte)1, (byte)1, (byte)0)]
  public void Given_InvalidTotalYield_When_ctor_Then_ValidationException(
    byte hp,
    byte attack,
    byte defense,
    byte specialAttack,
    byte specialDefense,
    byte speed)
  {
    ValidationException exception = Assert.Throws<ValidationException>(
      () => new FormYield(64, hp, attack, defense, specialAttack, specialDefense, speed));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "FormYieldValidator");
  }

  [Fact(DisplayName = "Create: it should reject an invalid yield contract.")]
  public void Given_InvalidContract_When_Create_Then_ValidationException()
  {
    TestFormYield source = new(0, 1, 0, 0, 0, 0, 0);

    ValidationException exception = Assert.Throws<ValidationException>(() => FormYield.Create(source));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "InclusiveBetweenValidator");
  }

  private sealed class TestFormYield(
    int experience,
    byte hp,
    byte attack,
    byte defense,
    byte specialAttack,
    byte specialDefense,
    byte speed) : IFormYield
  {
    public int Experience { get; } = experience;
    public byte HP { get; } = hp;
    public byte Attack { get; } = attack;
    public byte Defense { get; } = defense;
    public byte SpecialAttack { get; } = specialAttack;
    public byte SpecialDefense { get; } = specialDefense;
    public byte Speed { get; } = speed;
  }
}
