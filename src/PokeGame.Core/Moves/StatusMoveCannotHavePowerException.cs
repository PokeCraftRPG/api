namespace PokeGame.Core.Moves;

public sealed class StatusMoveCannotHavePowerException : DomainException
{
  public StatusMoveCannotHavePowerException(Move move, Power attemptedPower)
    : base("A status move cannot have power.")
  {
    Data["WorldId"] = move.WorldId.ToGuid();
    Data["MoveId"] = move.EntityId;
    Data["AttemptedPower"] = attemptedPower.Value;
    Data["PropertyName"] = nameof(Move.Power);
  }
}
