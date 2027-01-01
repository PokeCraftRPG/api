namespace PokeGame.Core.Trainers.Events;

public sealed record TrainerCreated(UniqueName UniqueName) : DomainEvent;
