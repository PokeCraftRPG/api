using FluentValidation;

namespace PokeGame.Core.Species;

[Trait(Traits.Category, Categories.Unit)]
public class SpeciesEggsTests
{
  [Fact(DisplayName = "It should default to undiscovered eggs with the maximum cycle count.")]
  public void Given_Defaults_When_ctor_Then_NoEggsDiscovered()
  {
    SpeciesEggs eggs = new();
    SpeciesEggs same = new(EggGroup.NoEggsDiscovered, null, SpeciesEggs.MaximumCycles);

    Assert.Equal(EggGroup.NoEggsDiscovered, eggs.PrimaryGroup);
    Assert.Null(eggs.SecondaryGroup);
    Assert.Equal(SpeciesEggs.MaximumCycles, eggs.Cycles);
    Assert.Equal(eggs, same);
    Assert.Equal(eggs.GetHashCode(), same.GetHashCode());
  }

  [Fact(DisplayName = "It should store a single defined egg group.")]
  public void Given_PrimaryGroup_When_ctor_Then_Stored()
  {
    SpeciesEggs eggs = new(EggGroup.Field);
    SpeciesEggs other = new(EggGroup.Monster);

    Assert.Equal(EggGroup.Field, eggs.PrimaryGroup);
    Assert.Null(eggs.SecondaryGroup);
    Assert.Equal(SpeciesEggs.MaximumCycles, eggs.Cycles);
    Assert.NotEqual(eggs, other);
  }

  [Fact(DisplayName = "It should store two distinct breedable egg groups.")]
  public void Given_SecondaryGroup_When_ctor_Then_Stored()
  {
    SpeciesEggs eggs = new(EggGroup.Monster, EggGroup.Dragon, 40);
    SpeciesEggs same = new(EggGroup.Monster, EggGroup.Dragon, 40);

    Assert.Equal(EggGroup.Monster, eggs.PrimaryGroup);
    Assert.Equal(EggGroup.Dragon, eggs.SecondaryGroup);
    Assert.Equal((byte)40, eggs.Cycles);
    Assert.Equal(eggs, same);
  }

  [Fact(DisplayName = "Create: it should copy a valid eggs contract.")]
  public void Given_Contract_When_Create_Then_Copied()
  {
    TestSpeciesEggs source = new(EggGroup.Water1, EggGroup.Fairy, 20);

    SpeciesEggs eggs = SpeciesEggs.Create(source);

    Assert.Equal(EggGroup.Water1, eggs.PrimaryGroup);
    Assert.Equal(EggGroup.Fairy, eggs.SecondaryGroup);
    Assert.Equal((byte)20, eggs.Cycles);
  }

  [Theory(DisplayName = "It should accept Ditto and undiscovered eggs when no secondary group is set.")]
  [InlineData(EggGroup.Ditto)]
  [InlineData(EggGroup.NoEggsDiscovered)]
  public void Given_ExclusivePrimaryGroup_When_ctor_Then_Created(EggGroup primaryGroup)
  {
    SpeciesEggs eggs = new(primaryGroup);

    Assert.Equal(primaryGroup, eggs.PrimaryGroup);
    Assert.Null(eggs.SecondaryGroup);
  }

  [Theory(DisplayName = "It should accept the inclusive egg cycle bounds.")]
  [InlineData(SpeciesEggs.MinimumCycles)]
  [InlineData(SpeciesEggs.MaximumCycles)]
  public void Given_BoundaryCycles_When_ctor_Then_Created(byte cycles)
  {
    SpeciesEggs eggs = new(EggGroup.Field, cycles: cycles);

    Assert.Equal(cycles, eggs.Cycles);
  }

  [Theory(DisplayName = "It should reject a secondary group for Ditto or undiscovered eggs.")]
  [InlineData(EggGroup.Ditto)]
  [InlineData(EggGroup.NoEggsDiscovered)]
  public void Given_ExclusivePrimaryWithSecondary_When_ctor_Then_ValidationException(EggGroup primaryGroup)
  {
    ValidationException exception = Assert.Throws<ValidationException>(
      () => new SpeciesEggs(primaryGroup, EggGroup.Field));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "NullValidator");
  }

  [Theory(DisplayName = "It should reject a secondary group that cannot form a breeding pair.")]
  [InlineData(EggGroup.Field, EggGroup.Field)]
  [InlineData(EggGroup.Field, EggGroup.Ditto)]
  [InlineData(EggGroup.Field, EggGroup.NoEggsDiscovered)]
  public void Given_InvalidSecondaryGroup_When_ctor_Then_ValidationException(
    EggGroup primaryGroup,
    EggGroup secondaryGroup)
  {
    ValidationException exception = Assert.Throws<ValidationException>(
      () => new SpeciesEggs(primaryGroup, secondaryGroup));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "NotEqualValidator");
  }

  [Theory(DisplayName = "It should reject an undefined egg group.")]
  [InlineData((EggGroup)(-1), null)]
  [InlineData((EggGroup)99, null)]
  [InlineData(EggGroup.Field, (EggGroup)99)]
  public void Given_UndefinedGroup_When_ctor_Then_ValidationException(EggGroup primaryGroup, EggGroup? secondaryGroup)
  {
    ValidationException exception = Assert.Throws<ValidationException>(
      () => new SpeciesEggs(primaryGroup, secondaryGroup));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "EnumValidator");
  }

  [Theory(DisplayName = "It should reject egg cycles outside the inclusive bounds.")]
  [InlineData((byte)0)]
  [InlineData((byte)(SpeciesEggs.MaximumCycles + 1))]
  [InlineData(byte.MaxValue)]
  public void Given_OutOfRangeCycles_When_ctor_Then_ValidationException(byte cycles)
  {
    ValidationException exception = Assert.Throws<ValidationException>(
      () => new SpeciesEggs(EggGroup.Field, cycles: cycles));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "InclusiveBetweenValidator");
  }

  [Fact(DisplayName = "Create: it should reject an invalid eggs contract.")]
  public void Given_InvalidContract_When_Create_Then_ValidationException()
  {
    TestSpeciesEggs source = new(EggGroup.Ditto, EggGroup.Field, 20);

    ValidationException exception = Assert.Throws<ValidationException>(() => SpeciesEggs.Create(source));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "NullValidator");
  }

  private sealed class TestSpeciesEggs(EggGroup primaryGroup, EggGroup? secondaryGroup, byte cycles) : ISpeciesEggs
  {
    public EggGroup PrimaryGroup { get; } = primaryGroup;
    public EggGroup? SecondaryGroup { get; } = secondaryGroup;
    public byte Cycles { get; } = cycles;
  }
}
