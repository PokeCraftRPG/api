namespace PokeGame.Core.Items.Events;

public sealed record ItemSpriteChanged(Url? Sprite) : DomainEvent;
