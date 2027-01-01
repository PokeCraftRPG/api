using PokeGame.Core.Trainers.Events;
using PokeGame.Core.Worlds;

namespace PokeGame.Core.Trainers;

public sealed class Trainer : AggregateRoot, IEntityProvider
{
  public const string EntityType = "Trainer";

  public new TrainerId Id => new(base.Id);
  public WorldId WorldId => Id.WorldId;
  public Guid EntityId => Id.EntityId;

  private Key? _key = null;
  public Key Key => _key ?? throw new InvalidOperationException("The trainer has not been initialized.");
  public Name? Name { get; private set; }
  public Description? Description { get; private set; }

  public License? License { get; private set; }
  public Gender? Gender { get; private set; }
  public Money Money { get; private set; } = new();
  public Url? Sprite { get; private set; }

  public UserId? PlayerId { get; private set; }

  public Trainer() : base()
  {
  }

  public Trainer(TrainerId trainerId, Key key, DateTime? createdOn = null, UserId? userId = null)
    : base(trainerId.StreamId)
  {
    Raise(new TrainerCreated(key), createdOn, userId);
  }
  private void Handle(TrainerCreated @event)
  {
    _key = @event.Key;
  }

  public void Delete(DateTime? deletedOn = null, UserId? userId = null)
  {
    if (!IsDeleted)
    {
      Raise(new TrainerDeleted(), deletedOn, userId);
    }
  }

  public void Describe(Description? description, DateTime? describedOn = null, UserId? userId = null)
  {
    if (!Equals(Description, description))
    {
      Raise(new TrainerDescribed(description), describedOn, userId);
    }
  }
  private void Handle(TrainerDescribed @event)
  {
    Description = @event.Description;
  }

  public EntityKey GetEntityKey() => new(EntityType, EntityId, WorldId);

  public void Rename(Name? name, DateTime? renamedOn = null, UserId? userId = null)
  {
    if (!Equals(Name, name))
    {
      Raise(new TrainerRenamed(name), renamedOn, userId);
    }
  }
  private void Handle(TrainerRenamed @event)
  {
    Name = @event.Name;
  }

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

  public void SetKey(Key key, DateTime? changedOn = null, UserId? userId = null)
  {
    if (!Equals(Key, key))
    {
      Raise(new TrainerKeyChanged(key), changedOn, userId);
    }
  }
  private void Handle(TrainerKeyChanged @event)
  {
    _key = @event.Key;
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

  public override string ToString() => $"{Name?.Value ?? Key.Value} | {base.ToString()}";
}
