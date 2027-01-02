using PokeGame.Builders;

namespace PokeGame.Core.Forms;

[Trait(Traits.Category, Categories.Unit)]
public class InvalidFormCategoryTransitionExceptionTests
{
  [Fact(DisplayName = "It should expose the form identity and the attempted category.")]
  public void Given_FormAndCategory_When_ctor_Then_DetailsStored()
  {
    Form form = new FormBuilder().WithKey("pikachu").WithCategory(FormCategory.Mega).Build();

    InvalidFormCategoryTransitionException exception = new(form, FormCategory.Default);

    Assert.IsAssignableFrom<ConflictException>(exception);
    Assert.Equal("Only transitions between default and alternative forms are allowed.", exception.Message);
    Assert.Equal(form.WorldId, exception.Data["WorldId"]);
    Assert.Equal(form.EntityId, exception.Data["FormId"]);
    Assert.Equal(FormCategory.Mega, exception.Data["CurrentCategory"]);
    Assert.Equal(FormCategory.Default, exception.Data["AttemptedCategory"]);
  }
}
