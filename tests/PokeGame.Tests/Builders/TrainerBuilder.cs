using Bogus;
using PokeGame.Core;
using PokeGame.Core.Trainers;
using PokeGame.Core.Worlds;

namespace PokeGame.Builders;

public class TrainerBuilder
{
  private readonly Faker _faker = new();

  private WorldId? _worldId;
  private Guid? _id;
  private string? _uniqueName;
  private DateTime? _createdOn;
  private UserId? _userId;
  private bool _displayNameSet;
  private string? _displayName;
  private bool _descriptionSet;
  private string? _description;
  private bool _genderSet;
  private Gender? _gender;
  private bool _licenseSet;
  private string? _license;
  private bool _moneySet;
  private int _money;
  private bool _spriteSet;
  private string? _sprite;
  private bool _playerIdSet;
  private UserId? _playerId;

  public TrainerBuilder WithWorldId(WorldId worldId)
  {
    _worldId = worldId;
    return this;
  }

  public TrainerBuilder WithWorld(World world)
  {
    _worldId = world.Id;
    return this;
  }

  public TrainerBuilder WithId(Guid id)
  {
    _id = id;
    return this;
  }

  public TrainerBuilder WithUniqueName(string uniqueName)
  {
    _uniqueName = uniqueName;
    return this;
  }

  public TrainerBuilder WithCreatedOn(DateTime createdOn)
  {
    _createdOn = createdOn;
    return this;
  }

  public TrainerBuilder WithUserId(UserId userId)
  {
    _userId = userId;
    return this;
  }

  public TrainerBuilder WithDisplayName(string? displayName)
  {
    _displayName = displayName;
    _displayNameSet = true;
    return this;
  }

  public TrainerBuilder WithDescription(string? description)
  {
    _description = description;
    _descriptionSet = true;
    return this;
  }

  public TrainerBuilder WithGender(Gender? gender)
  {
    _gender = gender;
    _genderSet = true;
    return this;
  }

  public TrainerBuilder WithLicense(string? license)
  {
    _license = license;
    _licenseSet = true;
    return this;
  }

  public TrainerBuilder WithMoney(int money)
  {
    _money = money;
    _moneySet = true;
    return this;
  }

  public TrainerBuilder WithSprite(string? sprite)
  {
    _sprite = sprite;
    _spriteSet = true;
    return this;
  }

  public TrainerBuilder WithPlayerId(UserId? playerId)
  {
    _playerId = playerId;
    _playerIdSet = true;
    return this;
  }

  public Trainer Build()
  {
    WorldId worldId = _worldId ?? WorldId.NewId();
    TrainerId trainerId = new(worldId, _id ?? Guid.NewGuid());
    UniqueName uniqueName = new(_uniqueName ?? _faker.Internet.DomainWord());
    Trainer trainer = new(trainerId, uniqueName, _createdOn, _userId);
    if (_displayNameSet || _descriptionSet)
    {
      trainer.Update(
        _displayNameSet ? new Optional<DisplayName>(DisplayName.TryCreate(_displayName)) : null,
        _descriptionSet ? new Optional<Description>(Description.TryCreate(_description)) : null);
    }
    if (_genderSet)
    {
      trainer.SetGender(_gender);
    }
    if (_licenseSet)
    {
      trainer.SetLicense(License.TryCreate(_license));
    }
    if (_moneySet)
    {
      trainer.SetMoney(new Money(_money));
    }
    if (_spriteSet)
    {
      trainer.SetSprite(Url.TryCreate(_sprite));
    }
    if (_playerIdSet)
    {
      trainer.SetPlayer(_playerId);
    }

    return trainer;
  }
}
