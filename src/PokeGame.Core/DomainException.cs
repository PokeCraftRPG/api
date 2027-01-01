namespace PokeGame.Core;

public abstract class DomainException : Exception
{
  protected DomainException(string? message = null, Exception? innerException = null) : base(message, innerException)
  {
  }
}
