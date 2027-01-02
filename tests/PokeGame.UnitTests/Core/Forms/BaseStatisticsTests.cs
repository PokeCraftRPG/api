using FluentValidation;

namespace PokeGame.Core.Forms;

[Trait(Traits.Category, Categories.Unit)]
public class BaseStatisticsTests
{
  [Fact(DisplayName = "It should store every base statistic and compare equal instances.")]
  public void Given_ValidStatistics_When_ctor_Then_Stored()
  {
    BaseStatistics statistics = new(35, 55, 40, 50, 50, 90);
    BaseStatistics same = new(35, 55, 40, 50, 50, 90);
    BaseStatistics other = new(60, 90, 55, 90, 80, 110);

    Assert.Equal((byte)35, statistics.HP);
    Assert.Equal((byte)55, statistics.Attack);
    Assert.Equal((byte)40, statistics.Defense);
    Assert.Equal((byte)50, statistics.SpecialAttack);
    Assert.Equal((byte)50, statistics.SpecialDefense);
    Assert.Equal((byte)90, statistics.Speed);
    Assert.Equal(statistics, same);
    Assert.Equal(statistics.GetHashCode(), same.GetHashCode());
    Assert.NotEqual(statistics, other);
  }

  [Fact(DisplayName = "Create: it should copy a valid statistics contract.")]
  public void Given_Contract_When_Create_Then_Copied()
  {
    TestBaseStatistics source = new(35, 55, 40, 50, 50, 90);

    BaseStatistics statistics = BaseStatistics.Create(source);

    Assert.Equal((byte)35, statistics.HP);
    Assert.Equal((byte)55, statistics.Attack);
    Assert.Equal((byte)40, statistics.Defense);
    Assert.Equal((byte)50, statistics.SpecialAttack);
    Assert.Equal((byte)50, statistics.SpecialDefense);
    Assert.Equal((byte)90, statistics.Speed);
  }

  [Theory(DisplayName = "It should accept the inclusive base statistic bounds.")]
  [InlineData((byte)1)]
  [InlineData(byte.MaxValue)]
  public void Given_BoundaryStatistics_When_ctor_Then_Created(byte value)
  {
    BaseStatistics statistics = new(value, value, value, value, value, value);

    Assert.Equal(value, statistics.HP);
    Assert.Equal(value, statistics.Attack);
    Assert.Equal(value, statistics.Defense);
    Assert.Equal(value, statistics.SpecialAttack);
    Assert.Equal(value, statistics.SpecialDefense);
    Assert.Equal(value, statistics.Speed);
  }

  [Theory(DisplayName = "It should reject a base statistic of zero.")]
  [InlineData((byte)0, (byte)1, (byte)1, (byte)1, (byte)1, (byte)1)]
  [InlineData((byte)1, (byte)0, (byte)1, (byte)1, (byte)1, (byte)1)]
  [InlineData((byte)1, (byte)1, (byte)0, (byte)1, (byte)1, (byte)1)]
  [InlineData((byte)1, (byte)1, (byte)1, (byte)0, (byte)1, (byte)1)]
  [InlineData((byte)1, (byte)1, (byte)1, (byte)1, (byte)0, (byte)1)]
  [InlineData((byte)1, (byte)1, (byte)1, (byte)1, (byte)1, (byte)0)]
  public void Given_ZeroStatistic_When_ctor_Then_ValidationException(
    byte hp,
    byte attack,
    byte defense,
    byte specialAttack,
    byte specialDefense,
    byte speed)
  {
    ValidationException exception = Assert.Throws<ValidationException>(
      () => new BaseStatistics(hp, attack, defense, specialAttack, specialDefense, speed));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "GreaterThanValidator");
  }

  [Fact(DisplayName = "Create: it should reject an invalid statistics contract.")]
  public void Given_InvalidContract_When_Create_Then_ValidationException()
  {
    TestBaseStatistics source = new(0, 55, 40, 50, 50, 90);

    ValidationException exception = Assert.Throws<ValidationException>(() => BaseStatistics.Create(source));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "GreaterThanValidator");
  }

  private sealed class TestBaseStatistics(
    byte hp,
    byte attack,
    byte defense,
    byte specialAttack,
    byte specialDefense,
    byte speed) : IBaseStatistics
  {
    public byte HP { get; } = hp;
    public byte Attack { get; } = attack;
    public byte Defense { get; } = defense;
    public byte SpecialAttack { get; } = specialAttack;
    public byte SpecialDefense { get; } = specialDefense;
    public byte Speed { get; } = speed;
  }
}
