namespace PokeGame.Core.Trainers.Events;

public sealed record TrainerPlayerChanged(UserId? PlayerId) : DomainEvent;
