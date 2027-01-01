using Bogus;
using PokeGame.Builders;
using PokeGame.Core.Items.Events;
using PokeGame.Core.Worlds;

namespace PokeGame.Core.Items;

[Trait(Traits.Category, Categories.Unit)]
public class ItemTests
{
  private readonly Faker _faker = new();

  [Fact(DisplayName = "It should construct an item from its id, category and key.")]
  public void Given_Arguments_When_ctor_Then_Item()
  {
    World world = new WorldBuilder().WithKey("kanto").Build();
    ItemId id = ItemId.NewId(world.Id);
    DateTime createdOn = new(2026, 2, 3, 4, 5, 6, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    Item item = new(id, ItemCategory.Medicine, new Key("  potion  "), createdOn, userId);

    Assert.Equal(id, item.Id);
    Assert.Equal(world.Id, item.WorldId);
    Assert.Equal(id.EntityId, item.EntityId);
    Assert.Equal(ItemCategory.Medicine, item.Category);
    Assert.Equal("potion", item.Key.Value);
    Assert.Null(item.Name);
    Assert.Null(item.Description);
    Assert.Null(item.Price);
    Assert.Null(item.Sprite);
    Assert.Equal(1, item.Version);
    Assert.Equal(createdOn, item.CreatedOn);
    Assert.Equal(userId, item.CreatedBy);
    Assert.False(item.IsDeleted);

    EntityKey entity = item.GetEntityKey();
    Assert.Equal(Item.EntityType, entity.Type);
    Assert.Equal(id.EntityId, entity.Id);
    Assert.Equal(world.Id, entity.WorldId);

    ItemCreated created = Assert.IsType<ItemCreated>(Assert.Single(item.Changes));
    Assert.Equal(ItemCategory.Medicine, created.Category);
    Assert.Equal("potion", created.Key.Value);
  }

  [Fact(DisplayName = "It should generate an identifier and leave the actor empty when none is supplied.")]
  public void Given_Defaults_When_ctor_Then_GeneratedIdAndEmptyActor()
  {
    Item item = new ItemBuilder().WithKey("defaults").Build();

    Assert.NotEqual(Guid.Empty, item.EntityId);
    Assert.Equal("defaults", item.Key.Value);
    Assert.Equal(item.WorldId, item.GetEntityKey().WorldId);
    Assert.Equal(ItemCategory.Medicine, item.Category);
    Assert.Null(item.Price);
    Assert.Null(item.Sprite);
    Assert.Null(item.CreatedBy);
  }

  [Theory(DisplayName = "It should accept every defined item category.")]
  [InlineData(ItemCategory.Other)]
  [InlineData(ItemCategory.Battle)]
  [InlineData(ItemCategory.Berry)]
  [InlineData(ItemCategory.Key)]
  [InlineData(ItemCategory.Machine)]
  [InlineData(ItemCategory.Material)]
  [InlineData(ItemCategory.Medicine)]
  [InlineData(ItemCategory.PokeBall)]
  [InlineData(ItemCategory.Treasure)]
  public void Given_DefinedCategory_When_ctor_Then_CategoryStored(ItemCategory category)
  {
    Item item = new ItemBuilder().WithCategory(category).WithKey("categorized").Build();

    Assert.Equal(category, item.Category);
    ItemCreated created = Assert.IsType<ItemCreated>(Assert.Single(item.Changes));
    Assert.Equal(category, created.Category);
  }

  [Theory(DisplayName = "It should throw ArgumentOutOfRangeException when the item category is not defined.")]
  [InlineData((ItemCategory)(-1))]
  [InlineData((ItemCategory)99)]
  public void Given_UndefinedCategory_When_ctor_Then_ArgumentOutOfRangeException(ItemCategory category)
  {
    ItemId id = ItemId.NewId(WorldId.NewId());

    ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(
      () => new Item(id, category, new Key("potion")));

    Assert.Equal("category", exception.ParamName);
  }

  [Fact(DisplayName = "It should throw when reading the key before initialization.")]
  public void Given_Uninitialized_When_AccessingKey_Then_InvalidOperationException()
  {
    Item item = new();

    Assert.Throws<InvalidOperationException>(() => item.Key);
  }

  [Fact(DisplayName = "It should throw when reading the identifier before initialization.")]
  public void Given_Uninitialized_When_AccessingId_Then_ArgumentException()
  {
    Item item = new();

    Assert.Throws<ArgumentException>(() => item.Id);
  }

  [Fact(DisplayName = "SetKey: it should ignore a value that is unchanged.")]
  public void Given_SameKey_When_SetKey_Then_Ignored()
  {
    Item item = new ItemBuilder().WithKey("potion").Build();
    item.ClearChanges();

    item.SetKey(new Key("  potion  "));

    Assert.False(item.HasChanges);
    Assert.Equal("potion", item.Key.Value);
    Assert.Equal(1, item.Version);
  }

  [Fact(DisplayName = "SetKey: it should change the key and record an event.")]
  public void Given_NewKey_When_SetKey_Then_Changed()
  {
    Item item = new ItemBuilder().WithKey("potion").Build();
    item.ClearChanges();
    DateTime changedOn = new(2026, 4, 5, 6, 7, 8, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    item.SetKey(new Key("super-potion"), changedOn, userId);

    Assert.Equal("super-potion", item.Key.Value);
    Assert.Equal(2, item.Version);
    Assert.Equal(changedOn, item.UpdatedOn);
    Assert.Equal(userId, item.UpdatedBy);
    ItemKeyChanged changed = Assert.IsType<ItemKeyChanged>(Assert.Single(item.Changes));
    Assert.Equal("super-potion", changed.Key.Value);
  }

  [Fact(DisplayName = "SetKey: it should throw when the item has not been initialized.")]
  public void Given_Uninitialized_When_SetKey_Then_InvalidOperationException()
  {
    Item item = new();

    Assert.Throws<InvalidOperationException>(() => item.SetKey(new Key("potion")));
  }

  [Fact(DisplayName = "SetPrice: it should ignore a value that is unchanged, including an already empty price.")]
  public void Given_SamePrice_When_SetPrice_Then_Ignored()
  {
    Item item = new ItemBuilder().WithKey("potion").Build();
    item.ClearChanges();

    item.SetPrice(null);
    Assert.False(item.HasChanges);
    Assert.Null(item.Price);

    item.SetPrice(new Price(200));
    item.ClearChanges();
    item.SetPrice(new Price(200));

    Assert.False(item.HasChanges);
    Assert.Equal(200, item.Price?.Value);
    Assert.Equal(2, item.Version);
  }

  [Theory(DisplayName = "SetPrice: it should store a price at the inclusive bounds and record an event.")]
  [InlineData(Price.MinimumValue)]
  [InlineData(Price.MaximumValue)]
  public void Given_BoundaryPrice_When_SetPrice_Then_Changed(int value)
  {
    Item item = new ItemBuilder().WithKey("potion").Build();
    item.ClearChanges();
    DateTime changedOn = new(2026, 4, 5, 6, 7, 8, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    item.SetPrice(new Price(value), changedOn, userId);

    Assert.Equal(value, item.Price?.Value);
    Assert.Equal(changedOn, item.UpdatedOn);
    Assert.Equal(userId, item.UpdatedBy);
    ItemPriceChanged changed = Assert.IsType<ItemPriceChanged>(Assert.Single(item.Changes));
    Assert.Equal(value, changed.Price?.Value);
  }

  [Fact(DisplayName = "SetPrice: it should replace and clear the price.")]
  public void Given_Price_When_SetPrice_Then_ReplacedAndCleared()
  {
    Item item = new ItemBuilder().WithKey("potion").WithPrice(200).Build();
    item.ClearChanges();

    item.SetPrice(new Price(300));
    Assert.Equal(300, item.Price?.Value);
    ItemPriceChanged replaced = Assert.IsType<ItemPriceChanged>(Assert.Single(item.Changes));
    Assert.Equal(300, replaced.Price?.Value);

    item.ClearChanges();
    item.SetPrice(null);

    Assert.Null(item.Price);
    ItemPriceChanged cleared = Assert.IsType<ItemPriceChanged>(Assert.Single(item.Changes));
    Assert.Null(cleared.Price);
  }

  [Fact(DisplayName = "SetSprite: it should store a sprite URL and record an event.")]
  public void Given_Sprite_When_SetSprite_Then_Changed()
  {
    Item item = new ItemBuilder().WithKey("potion").Build();
    item.ClearChanges();
    DateTime changedOn = new(2026, 4, 5, 6, 7, 8, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());
    Url sprite = new("https://example.com/potion.png");

    item.SetSprite(sprite, changedOn, userId);

    Assert.Equal(sprite, item.Sprite);
    Assert.Equal(changedOn, item.UpdatedOn);
    Assert.Equal(userId, item.UpdatedBy);
    ItemSpriteChanged changed = Assert.IsType<ItemSpriteChanged>(Assert.Single(item.Changes));
    Assert.Equal(sprite, changed.Sprite);
  }

  [Fact(DisplayName = "SetSprite: it should ignore a value that is unchanged, including an already empty sprite.")]
  public void Given_SameSprite_When_SetSprite_Then_Ignored()
  {
    Item item = new ItemBuilder().WithKey("potion").Build();
    item.ClearChanges();

    item.SetSprite(null);
    Assert.False(item.HasChanges);
    Assert.Null(item.Sprite);

    item.SetSprite(new Url("https://example.com/potion.png"));
    item.ClearChanges();
    item.SetSprite(new Url("  https://example.com/potion.png  "));

    Assert.False(item.HasChanges);
    Assert.Equal("https://example.com/potion.png", item.Sprite?.Value);
  }

  [Fact(DisplayName = "SetSprite: it should replace and clear the sprite.")]
  public void Given_Sprite_When_SetSprite_Then_ReplacedAndCleared()
  {
    Item item = new ItemBuilder().WithKey("potion").WithSprite("https://example.com/potion.png").Build();
    item.ClearChanges();

    item.SetSprite(new Url("https://example.com/super-potion.png"));
    Assert.Equal("https://example.com/super-potion.png", item.Sprite?.Value);

    item.ClearChanges();
    item.SetSprite(null);

    Assert.Null(item.Sprite);
    ItemSpriteChanged cleared = Assert.IsType<ItemSpriteChanged>(Assert.Single(item.Changes));
    Assert.Null(cleared.Sprite);
  }

  [Fact(DisplayName = "Rename: it should ignore a value that is unchanged, including an already empty name.")]
  public void Given_SameName_When_Rename_Then_Ignored()
  {
    Item item = new ItemBuilder().WithKey("potion").Build();
    item.ClearChanges();

    item.Rename(null);
    Assert.False(item.HasChanges);
    Assert.Null(item.Name);

    item.Rename(new Name("Potion"));
    item.ClearChanges();
    item.Rename(new Name("  Potion  "));

    Assert.False(item.HasChanges);
    Assert.Equal("Potion", item.Name?.Value);
    Assert.Equal(2, item.Version);
  }

  [Fact(DisplayName = "Rename: it should set, replace and clear the name and record an event.")]
  public void Given_NewName_When_Rename_Then_Changed()
  {
    Item item = new ItemBuilder().WithKey("potion").Build();
    item.ClearChanges();
    DateTime renamedOn = new(2026, 5, 6, 7, 8, 9, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    item.Rename(new Name("Potion"), renamedOn, userId);

    Assert.Equal("Potion", item.Name?.Value);
    Assert.Equal(2, item.Version);
    Assert.Equal(renamedOn, item.UpdatedOn);
    Assert.Equal(userId, item.UpdatedBy);
    ItemRenamed renamed = Assert.IsType<ItemRenamed>(Assert.Single(item.Changes));
    Assert.Equal("Potion", renamed.Name?.Value);

    item.ClearChanges();
    item.Rename(new Name("Super Potion"));

    Assert.Equal("Super Potion", item.Name?.Value);
    ItemRenamed replaced = Assert.IsType<ItemRenamed>(Assert.Single(item.Changes));
    Assert.Equal("Super Potion", replaced.Name?.Value);

    item.ClearChanges();
    item.Rename(null);

    Assert.Null(item.Name);
    ItemRenamed cleared = Assert.IsType<ItemRenamed>(Assert.Single(item.Changes));
    Assert.Null(cleared.Name);
  }

  [Fact(DisplayName = "Describe: it should ignore a value that is unchanged, including an already empty description.")]
  public void Given_SameDescription_When_Describe_Then_Ignored()
  {
    Item item = new ItemBuilder().WithKey("potion").Build();
    item.ClearChanges();

    item.Describe(null);
    Assert.False(item.HasChanges);
    Assert.Null(item.Description);

    item.Describe(new Description("Restores 20 HP."));
    item.ClearChanges();
    item.Describe(new Description("  Restores 20 HP.  "));

    Assert.False(item.HasChanges);
    Assert.Equal("Restores 20 HP.", item.Description?.Value);
    Assert.Equal(2, item.Version);
  }

  [Fact(DisplayName = "Describe: it should set, replace and clear the description and record an event.")]
  public void Given_NewDescription_When_Describe_Then_Changed()
  {
    Item item = new ItemBuilder().WithKey("potion").Build();
    item.ClearChanges();
    DateTime describedOn = new(2026, 5, 6, 7, 8, 9, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    item.Describe(new Description("Restores 20 HP."), describedOn, userId);

    Assert.Equal("Restores 20 HP.", item.Description?.Value);
    Assert.Equal(2, item.Version);
    Assert.Equal(describedOn, item.UpdatedOn);
    Assert.Equal(userId, item.UpdatedBy);
    ItemDescribed described = Assert.IsType<ItemDescribed>(Assert.Single(item.Changes));
    Assert.Equal("Restores 20 HP.", described.Description?.Value);

    item.ClearChanges();
    item.Describe(new Description("Restores 50 HP."));

    Assert.Equal("Restores 50 HP.", item.Description?.Value);
    ItemDescribed replaced = Assert.IsType<ItemDescribed>(Assert.Single(item.Changes));
    Assert.Equal("Restores 50 HP.", replaced.Description?.Value);

    item.ClearChanges();
    item.Describe(null);

    Assert.Null(item.Description);
    ItemDescribed cleared = Assert.IsType<ItemDescribed>(Assert.Single(item.Changes));
    Assert.Null(cleared.Description);
  }

  [Fact(DisplayName = "Delete: it should delete the item and ignore a second deletion.")]
  public void Given_Item_When_Delete_Then_DeletedOnce()
  {
    Item item = new ItemBuilder().WithKey("potion").Build();
    item.ClearChanges();
    DateTime deletedOn = new(2026, 6, 7, 8, 9, 10, DateTimeKind.Utc);
    UserId userId = new(Guid.NewGuid());

    item.Delete(deletedOn, userId);

    Assert.True(item.IsDeleted);
    Assert.Equal(deletedOn, item.UpdatedOn);
    Assert.Equal(userId, item.UpdatedBy);
    Assert.IsType<ItemDeleted>(Assert.Single(item.Changes));

    item.ClearChanges();
    item.Delete();
    Assert.Empty(item.Changes);
    Assert.True(item.IsDeleted);
  }

  [Fact(DisplayName = "LoadFromChanges: it should restore an item from its event history.")]
  public void Given_History_When_LoadFromChanges_Then_StateRestored()
  {
    Item original = new ItemBuilder()
      .WithCategory(ItemCategory.PokeBall)
      .WithKey("poke-ball")
      .Build();
    original.Rename(new Name("Poké Ball"));
    original.Describe(new Description("A device for catching wild Pokémon."));
    original.SetPrice(new Price(200));
    original.SetSprite(new Url("https://example.com/poke-ball.png"));
    original.SetKey(new Key("great-ball"));
    original.SetPrice(new Price(600));
    original.Delete();

    Item restored = new();
    restored.LoadFromChanges(original.Id.StreamId, original.Changes);

    Assert.Equal(original.Id, restored.Id);
    Assert.Equal(original.WorldId, restored.WorldId);
    Assert.Equal(ItemCategory.PokeBall, restored.Category);
    Assert.Equal("great-ball", restored.Key.Value);
    Assert.Equal("Poké Ball", restored.Name?.Value);
    Assert.Equal("A device for catching wild Pokémon.", restored.Description?.Value);
    Assert.Equal(600, restored.Price?.Value);
    Assert.Equal("https://example.com/poke-ball.png", restored.Sprite?.Value);
    Assert.True(restored.IsDeleted);
    Assert.Equal(original.Version, restored.Version);
    Assert.False(restored.HasChanges);
  }

  [Fact(DisplayName = "Equals/GetHashCode/ToString: it should compare by identifier and prefer the name.")]
  public void Given_SameId_When_Equals_Then_True()
  {
    WorldId worldId = WorldId.NewId();
    Guid id = _faker.Random.Guid();
    Item left = new ItemBuilder().WithWorldId(worldId).WithId(id).WithKey("left").Build();
    Item right = new ItemBuilder().WithWorldId(worldId).WithId(id).WithKey("right").Build();
    left.Rename(new Name("Left Item"));

    Assert.True(left.Equals(right));
    Assert.Equal(left.GetHashCode(), right.GetHashCode());
    Assert.StartsWith("Left Item | ", left.ToString());
    Assert.Contains(left.Id.ToString(), left.ToString());
    Assert.StartsWith("right | ", right.ToString());
    Assert.False(left.Equals(new ItemBuilder().WithWorldId(worldId).Build()));
    Assert.False(left.Equals(new ItemBuilder().WithId(id).Build()));
    Assert.False(left.Equals(null));
  }
}
