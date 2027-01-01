using PokeGame.Core.Trainers.Events;
using PokeGame.Core.Worlds;

namespace PokeGame.Core.Trainers;

public sealed class Trainer : AggregateRoot, IEntityProvider
{
  public const string EntityType = "Trainer";

  public new TrainerId Id => new(base.Id);
  public WorldId WorldId => Id.WorldId;
  public Guid EntityId => Id.EntityId;

  private UniqueName? _uniqueName = null;
  public UniqueName UniqueName => _uniqueName ?? throw new InvalidOperationException("The trainer has not been initialized.");
  public DisplayName? DisplayName { get; private set; }
  public Description? Description { get; private set; }

  public License? License { get; private set; }
  public Gender? Gender { get; private set; }
  public Money Money { get; private set; } = new();
  public Url? Sprite { get; private set; }

  public UserId? PlayerId { get; private set; }

  public Trainer() : base()
  {
  }

  public Trainer(TrainerId trainerId, UniqueName uniqueName, DateTime? createdOn = null, UserId? userId = null)
    : base(trainerId.StreamId)
  {
    Raise(new TrainerCreated(uniqueName), createdOn, userId);
  }
  private void Handle(TrainerCreated @event)
  {
    _uniqueName = @event.UniqueName;
  }

  public void Delete(DateTime? deletedOn = null, UserId? userId = null)
  {
    if (!IsDeleted)
    {
      Raise(new TrainerDeleted(), deletedOn, userId);
    }
  }

  public EntityKey GetEntityKey() => new(EntityType, EntityId, WorldId);

  public void SetGender(Gender? gender, DateTime? changedOn = null, UserId? userId = null)
  {
    if (gender.HasValue && !Enum.IsDefined(gender.Value))
    {
      throw new ArgumentOutOfRangeException(nameof(gender));
    }

    if (!Equals(Gender, gender))
    {
      Raise(new TrainerGenderChanged(gender), changedOn, userId);
    }
  }
  private void Handle(TrainerGenderChanged @event)
  {
    Gender = @event.Gender;
  }

  public void SetLicense(License? license, DateTime? changedOn = null, UserId? userId = null)
  {
    if (!Equals(License, license))
    {
      Raise(new TrainerLicenseChanged(license), changedOn, userId);
    }
  }
  private void Handle(TrainerLicenseChanged @event)
  {
    License = @event.License;
  }

  public void SetMoney(Money money, DateTime? changedOn = null, UserId? userId = null)
  {
    if (!Equals(Money, money))
    {
      Raise(new TrainerMoneyChanged(money), changedOn, userId);
    }
  }
  private void Handle(TrainerMoneyChanged @event)
  {
    Money = @event.Money;
  }

  public void SetPlayer(UserId? playerId, DateTime? changedOn = null, UserId? userId = null)
  {
    if (!Equals(PlayerId, playerId))
    {
      Raise(new TrainerPlayerChanged(playerId), changedOn, userId);
    }
  }
  private void Handle(TrainerPlayerChanged @event)
  {
    PlayerId = @event.PlayerId;
  }

  public void SetSprite(Url? sprite, DateTime? changedOn = null, UserId? userId = null)
  {
    if (!Equals(Sprite, sprite))
    {
      Raise(new TrainerSpriteChanged(sprite), changedOn, userId);
    }
  }
  private void Handle(TrainerSpriteChanged @event)
  {
    Sprite = @event.Sprite;
  }

  public void SetUniqueName(UniqueName uniqueName, DateTime? changedOn = null, UserId? userId = null)
  {
    if (!Equals(UniqueName, uniqueName))
    {
      Raise(new TrainerUniqueNameChanged(uniqueName), changedOn, userId);
    }
  }
  private void Handle(TrainerUniqueNameChanged @event)
  {
    _uniqueName = @event.UniqueName;
  }

  public void Update(Optional<DisplayName>? displayName = null, Optional<Description>? description = null, DateTime? updatedOn = null, UserId? userId = null)
  {
    TrainerUpdated @event = new(
      displayName is null || Equals(displayName.Value, DisplayName) ? null : displayName,
      description is null || Equals(description.Value, Description) ? null : description);

    if (@event.HasChanges)
    {
      Raise(@event, updatedOn, userId);
    }
  }
  private void Handle(TrainerUpdated @event)
  {
    if (@event.DisplayName is not null)
    {
      DisplayName = @event.DisplayName.Value;
    }
    if (@event.Description is not null)
    {
      Description = @event.Description.Value;
    }
  }

  public override string ToString() => $"{DisplayName?.Value ?? UniqueName.Value} | {base.ToString()}";
}
