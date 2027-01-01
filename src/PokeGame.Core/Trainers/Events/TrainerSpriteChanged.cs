namespace PokeGame.Core.Trainers.Events;

public sealed record TrainerSpriteChanged(Url? Sprite) : DomainEvent;
