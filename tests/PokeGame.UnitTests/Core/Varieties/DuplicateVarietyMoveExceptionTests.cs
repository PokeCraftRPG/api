using PokeGame.Builders;
using PokeGame.Core.Moves;
using PokeGame.Core.Pokemon;

namespace PokeGame.Core.Varieties;

[Trait(Traits.Category, Categories.Unit)]
public class DuplicateVarietyMoveExceptionTests
{
  [Fact(DisplayName = "It should expose the variety, slot and duplicated move details.")]
  public void Given_LevelUpMove_When_ctor_Then_DetailsStored()
  {
    Variety variety = new VarietyBuilder().WithKey("pikachu").Build();
    Guid slotId = Guid.NewGuid();
    Move move = new MoveBuilder().WithWorldId(variety.WorldId).WithKey("thunder-shock").Build();
    VarietyMove varietyMove = new(move.Id, LearningMethod.LevelUp, new Level(5));

    DuplicateVarietyMoveException exception = new(variety, slotId, varietyMove);

    Assert.IsAssignableFrom<ConflictException>(exception);
    Assert.Equal("The specified move, learning method and level already exist on this variety.", exception.Message);
    Assert.Equal(variety.WorldId.ToGuid(), exception.Data["WorldId"]);
    Assert.Equal(variety.EntityId, exception.Data["VarietyId"]);
    Assert.Equal(slotId, exception.Data["VarietyMoveId"]);
    Assert.Equal(move.EntityId, exception.Data["MoveId"]);
    Assert.Equal(LearningMethod.LevelUp, exception.Data["LearningMethod"]);
    Assert.Equal((byte)5, exception.Data["Level"]);
  }

  [Fact(DisplayName = "It should store an empty level when the duplicated move is not learned by level-up.")]
  public void Given_ReminderMove_When_ctor_Then_LevelEmpty()
  {
    Variety variety = new VarietyBuilder().WithKey("pikachu").Build();
    Move move = new MoveBuilder().WithWorldId(variety.WorldId).WithKey("thunderbolt").Build();
    VarietyMove varietyMove = new(move.Id, LearningMethod.Reminder);

    DuplicateVarietyMoveException exception = new(variety, Guid.NewGuid(), varietyMove);

    Assert.Equal(LearningMethod.Reminder, exception.Data["LearningMethod"]);
    Assert.Null(exception.Data["Level"]);
  }
}
