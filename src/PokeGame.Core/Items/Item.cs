using PokeGame.Core.Items.Events;
using PokeGame.Core.Worlds;

namespace PokeGame.Core.Items;

public sealed class Item : AggregateRoot, IEntityProvider
{
  public const string EntityType = "Item";

  public new ItemId Id => new(base.Id);
  public WorldId WorldId => Id.WorldId;
  public Guid EntityId => Id.EntityId;

  public ItemCategory Category { get; private set; }

  private Key? _key = null;
  public Key Key => _key ?? throw new InvalidOperationException("The item has not been initialized.");
  public Name? Name { get; private set; }
  public Description? Description { get; private set; }

  public Price? Price { get; private set; }
  public Url? Sprite { get; private set; }

  public Item() : base()
  {
  }

  public Item(ItemId itemId, ItemCategory category, Key key, DateTime? createdOn = null, UserId? userId = null)
    : base(itemId.StreamId)
  {
    if (!Enum.IsDefined(category))
    {
      throw new ArgumentOutOfRangeException(nameof(category));
    }

    Raise(new ItemCreated(category, key), createdOn, userId);
  }
  private void Handle(ItemCreated @event)
  {
    Category = @event.Category;

    _key = @event.Key;
  }

  public void Delete(DateTime? deletedOn = null, UserId? userId = null)
  {
    if (!IsDeleted)
    {
      Raise(new ItemDeleted(), deletedOn, userId);
    }
  }

  public void Describe(Description? description, DateTime? describedOn = null, UserId? userId = null)
  {
    if (!Equals(Description, description))
    {
      Raise(new ItemDescribed(description), describedOn, userId);
    }
  }
  private void Handle(ItemDescribed @event)
  {
    Description = @event.Description;
  }

  public EntityKey GetEntityKey() => new(EntityType, EntityId, WorldId);

  public void Rename(Name? name, DateTime? renamedOn = null, UserId? userId = null)
  {
    if (!Equals(Name, name))
    {
      Raise(new ItemRenamed(name), renamedOn, userId);
    }
  }
  private void Handle(ItemRenamed @event)
  {
    Name = @event.Name;
  }

  public void SetKey(Key key, DateTime? changedOn = null, UserId? userId = null)
  {
    if (!Equals(Key, key))
    {
      Raise(new ItemKeyChanged(key), changedOn, userId);
    }
  }
  private void Handle(ItemKeyChanged @event)
  {
    _key = @event.Key;
  }

  public void SetPrice(Price? price, DateTime? changedOn = null, UserId? userId = null)
  {
    if (!Equals(Price, price))
    {
      Raise(new ItemPriceChanged(price), changedOn, userId);
    }
  }
  private void Handle(ItemPriceChanged @event)
  {
    Price = @event.Price;
  }

  public void SetSprite(Url? sprite, DateTime? changedOn = null, UserId? userId = null)
  {
    if (!Equals(Sprite, sprite))
    {
      Raise(new ItemSpriteChanged(sprite), changedOn, userId);
    }
  }
  private void Handle(ItemSpriteChanged @event)
  {
    Sprite = @event.Sprite;
  }

  public override string ToString() => $"{Name?.Value ?? Key.Value} | {base.ToString()}";
}
