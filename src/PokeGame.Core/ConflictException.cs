namespace PokeGame.Core;

public abstract class ConflictException : Exception
{
  protected ConflictException(string? message = null, Exception? innerException = null) : base(message, innerException)
  {
  }
}
