using FluentValidation;
using PokeGame.Builders;
using PokeGame.Core.Moves;
using PokeGame.Core.Pokemon;
using PokeGame.Core.Worlds;

namespace PokeGame.Core.Varieties;

[Trait(Traits.Category, Categories.Unit)]
public class VarietyMoveTests
{
  [Fact(DisplayName = "It should store a level-up move and compare it by properties.")]
  public void Given_LevelUp_When_ctor_Then_StoredAndCompared()
  {
    MoveId moveId = MoveId.NewId(WorldId.NewId());
    VarietyMove move = new(moveId, LearningMethod.LevelUp, new Level(5));
    VarietyMove same = new(new MoveId(moveId.Value), LearningMethod.LevelUp, new Level(5));
    VarietyMove otherLevel = new(moveId, LearningMethod.LevelUp, new Level(6));
    VarietyMove otherMethod = new(moveId, LearningMethod.Reminder);

    Assert.Equal(moveId, move.MoveId);
    Assert.Equal(LearningMethod.LevelUp, move.LearningMethod);
    Assert.Equal((byte)5, move.Level?.Value);
    Assert.Equal(move, same);
    Assert.Equal(move.GetHashCode(), same.GetHashCode());
    Assert.NotEqual(move, otherLevel);
    Assert.NotEqual(move, otherMethod);
    Assert.False(move.Equals(null));
  }

  [Theory(DisplayName = "It should store a move learned without a level.")]
  [InlineData(LearningMethod.Evolution)]
  [InlineData(LearningMethod.Reminder)]
  public void Given_NonLevelUp_When_ctor_Then_LevelEmpty(LearningMethod learningMethod)
  {
    MoveId moveId = MoveId.NewId(WorldId.NewId());

    VarietyMove move = new(moveId, learningMethod);

    Assert.Equal(moveId, move.MoveId);
    Assert.Equal(learningMethod, move.LearningMethod);
    Assert.Null(move.Level);
  }

  [Theory(DisplayName = "It should accept level-up moves at the inclusive level bounds.")]
  [InlineData(Level.MinimumValue)]
  [InlineData(Level.MaximumValue)]
  public void Given_BoundaryLevel_When_ctor_Then_Created(byte value)
  {
    VarietyMove move = new(MoveId.NewId(WorldId.NewId()), LearningMethod.LevelUp, new Level(value));

    Assert.Equal(value, move.Level?.Value);
  }

  [Fact(DisplayName = "Create: it should copy the move identifier from a move aggregate.")]
  public void Given_Move_When_Create_Then_MoveIdCopied()
  {
    Move source = new MoveBuilder().WithKey("thunder-shock").Build();
    Level level = new(7);

    VarietyMove created = VarietyMove.Create(source, LearningMethod.LevelUp, level);

    Assert.Equal(source.Id, created.MoveId);
    Assert.Equal(LearningMethod.LevelUp, created.LearningMethod);
    Assert.Equal(level, created.Level);
  }

  [Fact(DisplayName = "It should reject a level-up move that has no level.")]
  public void Given_LevelUpWithoutLevel_When_ctor_Then_ValidationException()
  {
    ValidationException exception = Assert.Throws<ValidationException>(
      () => new VarietyMove(MoveId.NewId(WorldId.NewId()), LearningMethod.LevelUp));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "NotNullValidator");
  }

  [Theory(DisplayName = "It should reject a level on a move that is not learned by level-up.")]
  [InlineData(LearningMethod.Evolution)]
  [InlineData(LearningMethod.Reminder)]
  public void Given_NonLevelUpWithLevel_When_ctor_Then_ValidationException(LearningMethod learningMethod)
  {
    ValidationException exception = Assert.Throws<ValidationException>(
      () => new VarietyMove(MoveId.NewId(WorldId.NewId()), learningMethod, new Level(10)));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "NullValidator");
  }

  [Theory(DisplayName = "It should reject a learning method that is not defined.")]
  [InlineData((LearningMethod)(-1))]
  [InlineData((LearningMethod)99)]
  public void Given_UndefinedLearningMethod_When_ctor_Then_ValidationException(LearningMethod learningMethod)
  {
    ValidationException exception = Assert.Throws<ValidationException>(
      () => new VarietyMove(MoveId.NewId(WorldId.NewId()), learningMethod));

    Assert.Contains(exception.Errors, error => error.ErrorCode == "EnumValidator");
  }
}
