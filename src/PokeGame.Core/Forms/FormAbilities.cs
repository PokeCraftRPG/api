using FluentValidation;
using PokeGame.Core.Abilities;

namespace PokeGame.Core.Forms;

public sealed record FormAbilities
{
  public AbilityId PrimaryId { get; }
  public AbilityId? SecondaryId { get; }
  public AbilityId? HiddenId { get; }

  public FormAbilities(AbilityId primaryId, AbilityId? secondaryId = null, AbilityId? hiddenId = null)
  {
    PrimaryId = primaryId;
    SecondaryId = secondaryId;
    HiddenId = hiddenId;
    new Validator().ValidateAndThrow(this);
  }

  public static FormAbilities Create(Ability primary, Ability? secondary = null, Ability? hidden = null) => new(primary.Id, secondary?.Id, hidden?.Id);

  private sealed class Validator : AbstractValidator<FormAbilities>
  {
    public Validator()
    {
      RuleFor(x => x).Must(HaveDistinctAbilities)
        .WithErrorCode("FormAbilitiesValidator")
        .WithMessage("All abilities must be distinct.");
    }

    private static bool HaveDistinctAbilities(FormAbilities abilities)
    {
      HashSet<AbilityId> ids = [with(capacity: 3), abilities.PrimaryId];
      if (abilities.SecondaryId is not null && !ids.Add(abilities.SecondaryId))
      {
        return false;
      }
      if (abilities.HiddenId is not null && !ids.Add(abilities.HiddenId))
      {
        return false;
      }
      return true;
    }
  }
}
