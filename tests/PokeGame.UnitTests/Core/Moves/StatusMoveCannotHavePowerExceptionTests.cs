using PokeGame.Builders;

namespace PokeGame.Core.Moves;

[Trait(Traits.Category, Categories.Unit)]
public class StatusMoveCannotHavePowerExceptionTests
{
  [Fact(DisplayName = "It should expose the move identity and the attempted power.")]
  public void Given_StatusMoveAndPower_When_ctor_Then_DetailsStored()
  {
    Move move = new MoveBuilder().WithCategory(MoveCategory.Status).WithUniqueName("growl").Build();
    Power power = new(40);

    StatusMoveCannotHavePowerException exception = new(move, power);

    Assert.IsAssignableFrom<DomainException>(exception);
    Assert.Equal("A status move cannot have power.", exception.Message);
    Assert.Equal(move.WorldId.ToGuid(), exception.Data["WorldId"]);
    Assert.Equal(move.EntityId, exception.Data["MoveId"]);
    Assert.Equal(power.Value, exception.Data["AttemptedPower"]);
    Assert.Equal(nameof(Move.Power), exception.Data["PropertyName"]);
  }
}
