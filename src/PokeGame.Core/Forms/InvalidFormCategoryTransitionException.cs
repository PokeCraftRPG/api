namespace PokeGame.Core.Forms;

public sealed class InvalidFormCategoryTransitionException : ConflictException
{
  public InvalidFormCategoryTransitionException(Form form, FormCategory attemptedCategory)
    : base("Only transitions between default and alternative forms are allowed.")
  {
    Data["WorldId"] = form.WorldId;
    Data["FormId"] = form.EntityId;
    Data["CurrentCategory"] = form.Category;
    Data["AttemptedCategory"] = attemptedCategory;
  }
}
