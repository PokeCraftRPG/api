using System.Runtime.CompilerServices;

namespace PokeGame.Core;

public sealed class WorldMismatchException : Exception
{
  public WorldMismatchException(IEntityProvider sourceProvider, IEntityProvider targetProvider, string? paramName = null)
    : base("The entities do not belong to the same world.")
  {
    EntityKey source = sourceProvider.GetEntityKey();
    Data["SourceWorldId"] = source.WorldId;
    Data["SourceEntityType"] = source.Type;
    Data["SourceEntityId"] = source.Id;

    EntityKey target = targetProvider.GetEntityKey();
    Data["TargetWorldId"] = target.WorldId;
    Data["TargetEntityType"] = target.Type;
    Data["TargetEntityId"] = target.Id;

    Data["ParamName"] = paramName;
  }

  public static void ThrowIfMismatch(
    IEntityProvider sourceProvider,
    IEntityProvider targetProvider,
    [CallerArgumentExpression(nameof(targetProvider))] string? paramName = null)
  {
    EntityKey source = sourceProvider.GetEntityKey();
    EntityKey target = targetProvider.GetEntityKey();
    if (!Equals(source.WorldId, target.WorldId))
    {
      throw new WorldMismatchException(sourceProvider, targetProvider, paramName);
    }
  }
}
