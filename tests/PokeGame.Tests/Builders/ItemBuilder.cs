using Bogus;
using PokeGame.Core;
using PokeGame.Core.Items;
using PokeGame.Core.Worlds;

namespace PokeGame.Builders;

public class ItemBuilder
{
  private readonly Faker _faker = new();

  private WorldId? _worldId;
  private Guid? _id;
  private ItemCategory? _category;
  private string? _key;
  private DateTime? _createdOn;
  private UserId? _userId;
  private bool _nameSet;
  private string? _name;
  private bool _descriptionSet;
  private string? _description;
  private bool _priceSet;
  private int? _price;
  private bool _spriteSet;
  private string? _sprite;

  public ItemBuilder WithWorldId(WorldId worldId)
  {
    _worldId = worldId;
    return this;
  }

  public ItemBuilder WithWorld(World world)
  {
    _worldId = world.Id;
    return this;
  }

  public ItemBuilder WithId(Guid id)
  {
    _id = id;
    return this;
  }

  public ItemBuilder WithCategory(ItemCategory category)
  {
    _category = category;
    return this;
  }

  public ItemBuilder WithKey(string key)
  {
    _key = key;
    return this;
  }

  public ItemBuilder WithCreatedOn(DateTime createdOn)
  {
    _createdOn = createdOn;
    return this;
  }

  public ItemBuilder WithUserId(UserId userId)
  {
    _userId = userId;
    return this;
  }

  public ItemBuilder WithName(string? name)
  {
    _name = name;
    _nameSet = true;
    return this;
  }

  public ItemBuilder WithDescription(string? description)
  {
    _description = description;
    _descriptionSet = true;
    return this;
  }

  public ItemBuilder WithPrice(int? price)
  {
    _price = price;
    _priceSet = true;
    return this;
  }

  public ItemBuilder WithSprite(string? sprite)
  {
    _sprite = sprite;
    _spriteSet = true;
    return this;
  }

  public Item Build()
  {
    WorldId worldId = _worldId ?? WorldId.NewId();
    ItemId itemId = new(worldId, _id ?? Guid.NewGuid());
    ItemCategory category = _category ?? ItemCategory.Medicine;
    Key key = new(_key ?? _faker.Internet.DomainWord());
    Item item = new(itemId, category, key, _createdOn, _userId);
    if (_nameSet)
    {
      item.Rename(Name.TryCreate(_name));
    }
    if (_descriptionSet)
    {
      item.Describe(Description.TryCreate(_description));
    }
    if (_priceSet)
    {
      item.SetPrice(_price is null ? null : new Price(_price.Value));
    }
    if (_spriteSet)
    {
      item.SetSprite(Url.TryCreate(_sprite));
    }

    return item;
  }
}
